-- Connect to the built-in "postgres" database as the configured
-- PostgreSQL Microsoft Entra administrator.
SELECT *
FROM pgaadauth_create_principal(
    'id-sugarlog-api-dev-runtime',
    false,
    false
);

GRANT CONNECT ON DATABASE sugarlog
TO "id-sugarlog-api-dev-runtime";

-- After connecting to the "sugarlog" database and applying EF migrations:
GRANT USAGE ON SCHEMA public
TO "id-sugarlog-api-dev-runtime";

GRANT SELECT, INSERT, UPDATE, DELETE
ON ALL TABLES IN SCHEMA public
TO "id-sugarlog-api-dev-runtime";

GRANT USAGE, SELECT, UPDATE
ON ALL SEQUENCES IN SCHEMA public
TO "id-sugarlog-api-dev-runtime";