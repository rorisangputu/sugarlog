# ADR-008: Database migrations

- Status: Accepted
- Date: 2026-11-22

## Context

Sugar Log uses EF Core migrations with PostgreSQL. Development uses Prisma Postgres; production is planned for Azure Database for PostgreSQL. Prisma provides separate pooled and direct connection URLs.

## Decision

- Keep EF Core migrations in `SugarLog.Infrastructure/Persistence/Migrations`.
- Use the direct PostgreSQL connection URL for migration commands. Use the pooled URL for API runtime traffic.
- Generate migrations locally with `dotnet ef migrations add`.
- Apply migrations as a controlled deployment step. The API will not apply migrations automatically at startup.
- Before production migrations, take a database backup and confirm the migration has been reviewed.

## Rollback

- Before a migration is applied anywhere, remove it with `dotnet ef migrations remove` if it is incorrect.
- After a migration has been applied, prefer a new corrective migration that preserves data.
- Restore from backup only when a corrective migration cannot safely recover the database. Record the recovery steps and any data loss.

## Consequences

- Migration changes are reviewed and deployed explicitly.
- Local development and production use PostgreSQL, though their hosting providers differ.
- Integration tests must use PostgreSQL and a database isolated from personal development data.