# ADR-007: Web Authentication Library

- Status: Draft
- Date: 2026-11-10

## Context

The Next.js web app must sign users in with Entra External ID and call the protected API. Token handling should avoid local storage and favor secure server-side sessions or cookies where supported.

## Options

1. Use Microsoft's browser authentication library (MSAL).
2. Use a Next.js authentication library with an Entra provider.

## Proposed decision

Run a time-boxed, one-day spike comparing the options against the selected Entra flow, the Next.js hosting model, secure token handling, and the API scope. Record the selected library and any limitations in this ADR before implementing the integration.

## Consequences

The spike delays a permanent choice until the real flow is understood and should reduce rework. Keep access tokens out of local storage; prefer a server-side session or secure cookies if the chosen approach supports them. Add the findings and final decision here.
