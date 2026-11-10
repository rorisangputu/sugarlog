# ADR-005: Hosting

- Status: Draft
- Date: 2026-11-10

## Context

Health data should be hosted in South Africa where possible. The API and database need a supported Azure region, and the Next.js web app needs a hosting service that supports the required rendering mode.

## Options

1. Host the API and database in Azure South Africa North and select a compatible web host in the same region.
2. Use another Azure region or service if required capabilities are unavailable, documenting the data-location trade-off.
3. Choose a non-Azure host for the web app while keeping the API and database in South Africa.

## Proposed decision

Target Azure South Africa North (Johannesburg) for the API and database. Select the Next.js host only after verifying current regional availability and server-side rendering support. Use App Service for the web app as a documented fallback if needed.

## Consequences

The API and database can be located in South Africa, subject to service availability. The web hosting choice and any cross-region processing must be recorded after verification. Recheck service availability before implementation because offerings change.
