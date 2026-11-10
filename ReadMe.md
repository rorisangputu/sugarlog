# Sugar Log

Sugar Log is a project to help people record and review blood glucose readings. The initial build is focused on a small, accessible web experience and a secure API.

## Scope

The product records and displays readings. It does not diagnose conditions, recommend treatment, or replace advice from a qualified healthcare professional. Sprint 0 is for the project scaffold and a tested, deployable walking skeleton; it does not add user-facing features beyond the empty readings state.

Use synthetic data only in development and staging. Do not add real health information to this repository, test data, logs, or identity-provider records.

## Repository layout

- `api/` — backend API and related projects
- `web/` — web application
- `infra/` — infrastructure as code and deployment configuration
- `docs/` — project requirements, decisions, plans, and supporting documentation
- `scripts/` — development and maintenance scripts

## Development and tests

The scaffold and test commands will be documented here as the API and web projects are created. Sprint 0 will add automated tests for the backend and frontend, plus integration and browser checks. Run the relevant project test commands before opening a pull request.

## Documentation

Project requirements, stakeholder and persona information, the initiation document, and the Sprint 0 plan belong in `docs/`. Architecture decisions are recorded there as the project is set up.

Engineering practices and the current architecture decision drafts are documented in [`docs/engineering-standards.md`](docs/engineering-standards.md) and [`docs/adr/`](docs/adr/).

## Contributions

Work on a short-lived branch from `main` and keep changes small. Pull requests should identify the requirement or architecture decision they support and the tests that cover the change.
