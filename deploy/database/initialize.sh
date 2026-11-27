#!/bin/sh
set -eu

psql_admin() {
    PGPASSWORD="$DB_ADMIN_PASSWORD" \
        psql --username="$DB_ADMIN_USER" --dbname="$DB_DATABASE" "$@"
}

schema_exists() {
    psql_admin --tuples-only --no-align --command="$1" | tr -d '[:space:]'
}

psql_admin --set=ON_ERROR_STOP=1 \
    --set=app_user="$DB_APP_USER" \
    --set=app_password="$DB_APP_PASSWORD" <<'SQL'
SELECT format('CREATE ROLE %I LOGIN PASSWORD %L', :'app_user', :'app_password')
WHERE NOT EXISTS (
    SELECT 1
    FROM pg_roles
    WHERE rolname = :'app_user'
)
\gexec
SQL

if [ "$(schema_exists "SELECT to_regclass('public.language') IS NOT NULL;")" != "t" ]; then
    psql_admin --set=ON_ERROR_STOP=1 --file=/schema/001_initial_schema.sql
fi

if [ "$(schema_exists "SELECT to_regclass('identity.\"AspNetUsers\"') IS NOT NULL;")" != "t" ]; then
    psql_admin --set=ON_ERROR_STOP=1 --file=/schema/002_identity_schema.sql
fi

if [ "$(schema_exists "SELECT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'fk_learner_identity_user');")" != "t" ]; then
    psql_admin --set=ON_ERROR_STOP=1 --file=/schema/003_learner_identity_fk.sql
fi

# The approved MVP reference content is separate from the structural schema. Seed only missing
# German A1.1 records; later content changes remain an explicit reviewed deployment decision.
if [ "$(schema_exists "SELECT EXISTS (SELECT 1 FROM language WHERE code = 'de');")" != "t" ]; then
    psql_admin --set=ON_ERROR_STOP=1 --file=/content/001_german_a11_foundation.sql
fi

if [ "$(schema_exists "SELECT EXISTS (SELECT 1 FROM question);")" != "t" ]; then
    psql_admin --set=ON_ERROR_STOP=1 --file=/content/002_german_a11_questions.sql
fi

if [ "$(schema_exists "SELECT EXISTS (SELECT 1 FROM vocabulary_item);")" != "t" ]; then
    psql_admin --set=ON_ERROR_STOP=1 --file=/content/003_german_a11_vocabulary.sql
fi

psql_admin --set=ON_ERROR_STOP=1 --set=app_user="$DB_APP_USER" <<'SQL'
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
