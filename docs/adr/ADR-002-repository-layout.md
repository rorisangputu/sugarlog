# ADR-002: Repository Layout

- Status: Draft
- Date: 2026-11-10

## Context

The project is built by one developer and needs API, web, infrastructure, documentation, and scripts with a single change history and delivery pipeline.

## Options

1. A monorepo containing all project components.
2. Separate repositories for API, web, infrastructure, and documentation.

## Proposed decision

Use one monorepo with top-level `api/`, `web/`, `infra/`, `docs/`, and `scripts/` directories.

## Consequences

Changes across components can be reviewed and versioned together, and one pipeline can coordinate them. Repository checks must remain focused so unrelated changes do not make the workflow unnecessarily slow.
