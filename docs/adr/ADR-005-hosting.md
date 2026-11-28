# ADR-005: Hosting

- Status: Accepted
- Date: 2026-11-10

## Context

Health data should be hosted in South Africa where possible. The API and database need a supported Azure region, and the Next.js web app needs a hosting service that supports the required rendering mode.

The project must avoid Azure charges while the environment is inactive. Infrastructure can be defined and validated through Bicep without deploying paid services. Before deploying any hosting resource, confirm its cost while stopped and the cost or data impact of deleting it.

## Options

1. Host the API and database in Azure South Africa North and select a compatible web host in the same region.
2. Use another Azure region or service if required capabilities are unavailable, documenting the data-location trade-off.
3. Choose a non-Azure host for the web app while keeping the API and database in South Africa.

## Proposed decision

Host the Next.js frontend on Vercel using its standard Next.js deployment. Host the .NET API in Azure Container Apps and the production database in Azure Database for PostgreSQL Flexible Server, targeting South Africa North where each service is available. Manage Azure resources with Bicep; manage Vercel hosting separately

## Consequences

The API will be containerized. Its image can move to other container hosts later, though each host needs its own configuration.
Review data flows and Vercel’s plan terms before using real patient data or opening the app to external users.
No hosting services are deployed yet; review Azure costs before deploying them.
