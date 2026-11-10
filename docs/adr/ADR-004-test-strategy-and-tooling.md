# ADR-004: Test Strategy and Tooling

- Status: Draft
- Date: 2026-11-10

## Context

The system includes pure business rules, HTTP endpoints, SQL Server persistence, browser UI, and a sign-in flow. Tests need to be fast for routine changes while still checking database and browser boundaries realistically.

## Options

1. Use a test pyramid with unit, API, database integration, component, and end-to-end tests.
2. Rely mainly on manual testing and a small number of broad end-to-end tests.
3. Mock the database in all tests.

## Proposed decision

Use xUnit for backend tests, WebApplicationFactory for API tests, and Testcontainers with SQL Server for database integration tests. Use Vitest and Testing Library for web component tests, Mock Service Worker for API mocking, and Playwright with axe for browser and accessibility checks. Use fake authentication in automated API tests; reserve a real-token smoke test for staging.

## Consequences

Most business-rule tests remain quick and isolated, while database constraints, migrations, and browser journeys receive realistic coverage. Container and browser checks cost more time, so keep them focused and separate slower jobs where useful. Confirm the package choices when project scaffolds are created.
