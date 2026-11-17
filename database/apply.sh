#!/usr/bin/env bash
set -euo pipefail

# Gradivo database-first schema and content installer.
# Development reset is explicit. No EF migrations or scaffolding.

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"

DB_HOST="${DB_HOST:-127.0.0.1}"
DB_PORT="${DB_PORT:-5432}"
DB_NAME="${DB_NAME:?DB_NAME is required}"
DB_USER="${DB_USER:?DB_USER is required}"
DB_PASS="${DB_PASS:?DB_PASS is required}"
ENVIRONMENT="${ENVIRONMENT:-Development}"
DB_RESET="${DB_RESET:-0}"

export PGPASSWORD="$DB_PASS"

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

apply_script() {
    local file="$SCRIPT_DIR/$1"

    if [[ ! -f "$file" ]]; then
        echo "ERROR: SQL file not found: $file" >&2
        exit 1
    fi

    echo ">> Applying $1"
    psql_cmd -f "$file"
}

command -v psql >/dev/null 2>&1 || {
    echo "ERROR: psql is not installed." >&2
    exit 1
}

if [[ "$DB_RESET" != "0" && "$DB_RESET" != "1" ]]; then
    echo "ERROR: DB_RESET must be 0 or 1." >&2
    exit 1
fi

echo ">> Gradivo database installer"
echo ">> Host: $DB_HOST:$DB_PORT"
echo ">> Database: $DB_NAME"
echo ">> Environment: $ENVIRONMENT"
echo ">> Reset: $DB_RESET"

# Refuse dangerous reset targets.
if [[ "$DB_RESET" == "1" ]]; then
    if [[ "$ENVIRONMENT" != "Development" ]]; then
        echo "ERROR: Reset is allowed only in Development." >&2
        exit 1
    fi

    case "$DB_NAME" in
        postgres|template0|template1)
            echo "ERROR: Refusing to reset a system database." >&2
            exit 1
            ;;
    esac
fi

# Confirm that the target database is accessible.
psql_cmd -q -t -A -c "SELECT 1;" >/dev/null

existing_objects="0"

if [[ "$DB_RESET" == "1" ]]; then
    echo ">> Resetting public and identity schemas..."

    psql_cmd -c '
        BEGIN;
        DROP SCHEMA IF EXISTS public CASCADE;
        DROP SCHEMA IF EXISTS identity CASCADE;
        CREATE SCHEMA public;
        COMMIT;
    '
else
    existing_gradivo_baseline="$(psql_cmd -q -t -A -c "
        SELECT CASE WHEN
            to_regclass('public.language') IS NOT NULL
            AND to_regclass('public.language_level') IS NOT NULL
            AND to_regclass('public.learner') IS NOT NULL
            AND to_regclass('public.vocabulary_item') IS NOT NULL
        THEN 1 ELSE 0 END;
    ")"

    existing_objects="$(psql_cmd -q -t -A -c "
        SELECT CASE WHEN
            EXISTS (
                SELECT 1
                FROM information_schema.tables
                WHERE table_schema IN ('public', 'identity')
            )
            OR EXISTS (
                SELECT 1
                FROM pg_namespace
                WHERE nspname = 'identity'
            )
        THEN 1 ELSE 0 END;
    ")"

    if [[ "$existing_objects" != "0" && "$existing_gradivo_baseline" != "1" ]]; then
        echo "ERROR: Database contains objects but is not a recognized Gradivo baseline." >&2
        echo "Refusing to apply Gradivo upgrades to an unknown database." >&2
        exit 1
    fi
fi

if [[ "$DB_RESET" == "1" || "$existing_objects" == "0" ]]; then
    echo ">> Applying structural schema..."

    apply_script "schema/001_initial_schema.sql"
    apply_script "schema/002_identity_schema.sql"
    apply_script "schema/003_learner_identity_fk.sql"
    apply_script "schema/004_learner_vocabulary_inventory.sql"

    echo ">> Applying curriculum content..."

    apply_script "content/001_german_a11_foundation.sql"
    apply_script "content/002_german_a11_questions.sql"
    apply_script "content/003_german_a11_vocabulary.sql"
else
    learner_vocabulary_inventory_exists="$(psql_cmd -q -t -A -c "
        SELECT CASE WHEN
            to_regclass('public.learner_vocabulary_item') IS NOT NULL
        THEN 1 ELSE 0 END;
    ")"

    if [[ "$learner_vocabulary_inventory_exists" == "0" ]]; then
        echo ">> Applying additive schema upgrades..."
        apply_script "schema/004_learner_vocabulary_inventory.sql"
    else
        echo ">> All known additive schema upgrades are already applied."
    fi

    german_a11_vocabulary_exists="$(psql_cmd -q -t -A -c "
        SELECT CASE WHEN EXISTS (
            SELECT 1
            FROM vocabulary_item
            WHERE id = '019a6d00-0001-7000-8000-000000000401'::uuid
        ) THEN 1 ELSE 0 END;
    ")"

    if [[ "$german_a11_vocabulary_exists" == "0" ]]; then
        echo ">> Applying additive curriculum content..."
        apply_script "content/003_german_a11_vocabulary.sql"
    else
        echo ">> All known additive curriculum content is already applied."
    fi

    german_a11_additional_questions_exist="$(psql_cmd -q -t -A -c "
        SELECT CASE WHEN EXISTS (
            SELECT 1
            FROM question
            WHERE id = '019b1200-0003-7000-8000-000000000101'::uuid
        ) THEN 1 ELSE 0 END;
    ")"
fi

echo ">> Verifying table counts..."

psql_cmd -c "
    SELECT table_schema, COUNT(*) AS table_count
    FROM information_schema.tables
    WHERE table_schema IN ('public', 'identity')
      AND table_type = 'BASE TABLE'
    GROUP BY table_schema
    ORDER BY table_schema;
"

echo ">> Verifying question content..."

psql_cmd -c "
    SELECT question_type, COUNT(*) AS question_count
    FROM public.question
    GROUP BY question_type
    ORDER BY question_type;
"

echo ">> Gradivo database installation completed."
