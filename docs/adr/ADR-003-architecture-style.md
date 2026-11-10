# ADR-003: Architecture Style

- Status: Draft
- Date: 2026-11-10

## Context

Core reading rules should be testable without a web framework, database, or cloud service. The solution needs room for API, application, infrastructure, and domain responsibilities without overbuilding a solo project.

## Options

1. A layered or clean architecture with a framework-independent domain library.
2. A single web project with business logic mixed into endpoints and persistence.
3. A more distributed service architecture.

## Proposed decision

Use a small layered architecture. Keep the domain library free of external framework, database, and cloud dependencies. Add layers only where they support a clear boundary in the walking skeleton.

## Consequences

Business rules can be developed test-first and remain portable. The extra project boundaries add some setup overhead, so keep the initial design thin and avoid introducing services that the walking skeleton does not need.
