# ADR-001: Identity Provider and Tenant Design

- Status: Accepted
- Date: 2026-11-10

## Context

Sugar Log serves patients and carers, while the owner also needs administrative access to Azure. The current Business Requirements Document asks for phone OTP sign-in, but the Sprint 0 plan identifies a mismatch with Microsoft Entra External ID's customer sign-in methods and recommends email one-time passcode for the web MVP. Identity data may be processed outside South Africa; health data must stay out of identity claims and attributes.

## Options

1. Use Microsoft Entra External ID in a dedicated external tenant for patients and carers, with the existing workforce tenant reserved for owner administration.
2. Use a different customer identity provider that supports the required sign-in methods and regional constraints.
3. Defer real sign-in and use a development-only fake identity while validating the product approach.

## Proposed decision

Use Microsoft Entra External ID in a dedicated external tenant for patient and carer identity. For the web MVP, use email one-time passcode as the primary passwordless sign-in method; consider Google as an optional provider. Use the workforce tenant for owner administration. Keep identity data minimal and never put health data, readings, or thresholds in tokens, claims, or identity attributes.

## Consequences

Phone sign-in is not provided by this web identity flow; phone-based account linking for USSD/SMS is a later release concern. Identity processing geography must be disclosed and reviewed. Confirm tenant location, current sign-in capabilities, pricing, and the free tier before creating the tenant. Update FR-001 and related residency notes after the product decision is validated.

## Decision

Use Microsoft Entra External ID in a dedicated external tenant for patient and carer sign-in.

For the web MVP, enable:

- Email and password local accounts, managed by Entra.
- Google federation.
- Microsoft personal account federation.

Email verification codes may be used during registration or password reset; email OTP will not be the regular sign-in method. Sugar Log will not store passwords. A custom domain is not required for local development; register the localhost redirect URI.

Map each authenticated identity to an internal Sugar Log user by its stable issuer and subject. Do not automatically link accounts based only on matching email addresses. Keep health data out of tokens and identity attributes. Use the workforce tenant for owner administration.
