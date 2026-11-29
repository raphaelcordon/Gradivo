#!/bin/sh
set -eu

# Gradivo database-first schema and content installer.
# Numbered SQL files are the source of truth and are applied in lexical order.

SCRIPT_DIR=$(CDPATH= cd "$(dirname "$0")" && pwd)

DB_HOST=${DB_HOST:-127.0.0.1}
DB_PORT=${DB_PORT:-5432}
DB_NAME=${DB_NAME:?DB_NAME is required}
DB_USER=${DB_USER:?DB_USER is required}
DB_PASS=${DB_PASS:?DB_PASS is required}
ENVIRONMENT=${ENVIRONMENT:-Development}
DB_RESET=${DB_RESET:-0}
DB_APP_USER=${DB_APP_USER:-}
DB_APP_PASSWORD=${DB_APP_PASSWORD:-}

export PGPASSWORD=$DB_PASS
export LC_ALL=C

psql_cmd() {
    psql \
        -h "$DB_HOST" \
        -p "$DB_PORT" \
        -U "$DB_USER" \
        -d "$DB_NAME" \
        -X \
        -v ON_ERROR_STOP=1 \
        "$@"
}

has_migration() {
    migration_exists=$(psql_cmd \
        --tuples-only \
        --no-align <<SQL
SELECT EXISTS (
    SELECT 1
    FROM schema_migration
    WHERE migration_name = '$1'
);
SQL
)
    printf '%s' "$migration_exists" | tr -d '[:space:]'
}

record_migration() {
    psql_cmd <<SQL
INSERT INTO schema_migration (migration_name)
VALUES ('$1');
SQL
}

apply_pending_scripts() {
    directory=$1

    for script in "$SCRIPT_DIR"/"$directory"/[0-9][0-9][0-9]_*.sql; do
        [ -f "$script" ] || continue

        migration_name=$directory/${script##*/}

        if [ "$(has_migration "$migration_name")" = "t" ]; then
            echo ">> Already applied $migration_name"
            continue
        fi

        echo ">> Applying $migration_name"
        psql_cmd --file="$script"
        record_migration "$migration_name"
    done
}

if [ "$DB_RESET" != "0" ] && [ "$DB_RESET" != "1" ]; then
    echo "ERROR: DB_RESET must be 0 or 1." >&2
    exit 1
fi

if [ -n "$DB_APP_USER" ] || [ -n "$DB_APP_PASSWORD" ]; then
    if [ -z "$DB_APP_USER" ] || [ -z "$DB_APP_PASSWORD" ]; then
        echo "ERROR: DB_APP_USER and DB_APP_PASSWORD must be supplied together." >&2
        exit 1
    fi
fi

echo ">> Gradivo database installer"
echo ">> Host: $DB_HOST:$DB_PORT"
echo ">> Database: $DB_NAME"
echo ">> Environment: $ENVIRONMENT"
echo ">> Reset: $DB_RESET"

psql_cmd --command="SELECT 1;" >/dev/null

if [ "$DB_RESET" = "1" ]; then
    if [ "$ENVIRONMENT" != "Development" ]; then
        echo "ERROR: Reset is allowed only in Development." >&2
        exit 1
    fi

    case "$DB_NAME" in
        postgres|template0|template1)
            echo "ERROR: Refusing to reset a system database." >&2
            exit 1
            ;;
    esac

    echo ">> Resetting public and identity schemas..."
    psql_cmd <<'SQL'
BEGIN;
DROP SCHEMA IF EXISTS public CASCADE;
DROP SCHEMA IF EXISTS identity CASCADE;
CREATE SCHEMA public;
COMMIT;
SQL
fi

migration_table_exists=$(psql_cmd --tuples-only --no-align --command="
    SELECT to_regclass('public.schema_migration') IS NOT NULL;
" | tr -d '[:space:]')

if [ "$migration_table_exists" != "t" ]; then
    existing_objects=$(psql_cmd --tuples-only --no-align --command="
        SELECT EXISTS (
            SELECT 1
            FROM information_schema.tables
            WHERE table_schema IN ('public', 'identity')
        );
    " | tr -d '[:space:]')

    if [ "$existing_objects" = "t" ]; then
        echo "ERROR: Database has no Gradivo migration history and is not safe to upgrade automatically." >&2
        echo "Rebuild a disposable Development database, or establish an explicit migration baseline." >&2
        exit 1
    fi

    psql_cmd <<'SQL'
CREATE TABLE schema_migration (
    migration_name TEXT NOT NULL,
    applied_at_utc TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT pk_schema_migration PRIMARY KEY (migration_name)
);
SQL
fi

if [ -n "$DB_APP_USER" ]; then
    psql_cmd --set=app_user="$DB_APP_USER" --set=app_password="$DB_APP_PASSWORD" <<'SQL'
SELECT format('CREATE ROLE %I LOGIN PASSWORD %L', :'app_user', :'app_password')
WHERE NOT EXISTS (
    SELECT 1
    FROM pg_roles
    WHERE rolname = :'app_user'
)
\gexec
SQL
fi

apply_pending_scripts schema
apply_pending_scripts content

if [ -n "$DB_APP_USER" ]; then
    psql_cmd --set=app_user="$DB_APP_USER" <<'SQL'
SELECT format('GRANT USAGE ON SCHEMA public, identity TO %I', :'app_user')
\gexec

SELECT format('GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA public, identity TO %I', :'app_user')
\gexec

SELECT format('GRANT USAGE, SELECT ON ALL SEQUENCES IN SCHEMA public, identity TO %I', :'app_user')
\gexec

SELECT format(
    'ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO %I',
    :'app_user')
\gexec

SELECT format(
    'ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT USAGE, SELECT ON SEQUENCES TO %I',
    :'app_user')
\gexec

SELECT format(
    'ALTER DEFAULT PRIVILEGES IN SCHEMA identity GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO %I',
    :'app_user')
\gexec

SELECT format(
    'ALTER DEFAULT PRIVILEGES IN SCHEMA identity GRANT USAGE, SELECT ON SEQUENCES TO %I',
    :'app_user')
\gexec
SQL
fi

echo ">> Gradivo database installation completed."
