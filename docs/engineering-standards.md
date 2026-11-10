# Engineering Standards

These standards guide work during Sprint 0. Where a requirement defines a stricter acceptance criterion, the requirement takes precedence. The Business Requirements Document is the source for product acceptance; its section 14 defines when a requirement is done.

## Test-driven development

Use the red, green, refactor cycle:

1. Write one test for one observable behaviour.
2. Run it and confirm it fails for the expected reason.
3. Make the smallest production change that makes it pass.
4. Refactor while keeping the test suite green.

Do not add production behaviour without a failing test first. Tests should be fast, deterministic, and independent of run order. Avoid testing implementation details and avoid mocking code owned by this project; use test doubles at genuine external boundaries. Control time through a clock abstraction. Every bug fix starts with a regression test. Fix or remove flaky tests in the same working day.

## Definition of Ready

A work item is ready when:

- It has a stable requirement or architecture decision ID and a clear outcome.
- Its acceptance criteria are specific enough to verify.
- Dependencies, assumptions, and any open product questions are identified.
- The relevant business rules and non-functional requirements are known.
- The work can be delivered and reviewed as a small change.

Items marked “To validate” in the requirements need the stated evidence or decision before implementation depends on that assumption.

## Definition of Done

A work item is done when:

- Its acceptance criteria pass in automated tests or documented manual checks.
- Any business rule it touches is covered by a test, and relevant accessibility, performance, and security targets are met.
- User-facing copy is plain language and includes the disclaimer where required.
- Required formatting, lint, build, and test checks pass.
- The change has been reviewed, its requirement or ADR trace is recorded, and it is deployed to staging and checked on a real mid-range phone when it is a user-facing change.

For Sprint 0 scaffolding or internal documentation that is not deployable, the staging and phone check does not apply. Sprint 0's walking skeleton still must satisfy the sprint exit criteria before Sprint 0 is complete.

## Test names and locations

Organize tests by the production project or feature they cover, and keep the test project separate from production code. Backend unit tests live in corresponding `*.Tests` projects; API-level tests use the API test project; database integration tests are clearly separated and use the real SQL Server test container. Web component and unit tests live beside the related feature or in a matching test directory; browser journeys live in a dedicated end-to-end test directory.

Name tests in plain language as `MethodOrFeature_State_ExpectedOutcome` for xUnit and use descriptive `describe` / `it` or `test` phrases for Vitest. Names should state the behaviour and result, for example, “ConvertMmolValue_EnteredAsMmol_StoresCanonicalMgDlValue” or “shows an empty state when the user has no readings.” Each test should assert one primary behaviour. Use shared setup only when it makes the test easier to understand.

## Compiler, formatting, and lint rules

- Backend projects must enable nullable reference types and treat compiler warnings as errors.
- Frontend TypeScript projects must use strict mode.
- Format backend code with `dotnet format` and use its compiler and analyzer diagnostics as the backend lint checks.
- Format web code with Prettier and lint it with ESLint; run both in local development and in pull request checks.
- Keep settings in checked-in project or repository configuration so a fresh clone receives the same rules.
- Do not suppress a warning or lint rule without a narrow reason documented next to the suppression.

These are required for project configuration as the API and web scaffold are created; the current repository does not yet contain those project files.

## Repository security and dependency hygiene

- Enable secret scanning and push protection where available, and dependency review for pull requests in GitHub repository settings.
- Keep dependency update automation enabled for the ecosystems used by the repository.
- Review dependency alerts and proposed updates; do not commit credentials, tokens, local secrets, or health data.
- Use synthetic data in development and staging.

## Pull request expectations

Every pull request identifies the requirement or ADR it serves, summarizes the behaviour or documentation change, and lists the tests or checks that cover it. Keep the branch short-lived and the change small enough to review. Do not merge with failing required checks.
