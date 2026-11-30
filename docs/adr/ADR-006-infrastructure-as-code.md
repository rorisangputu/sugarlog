# ADR-006: Infrastructure as Code

- Status: Accepted
- Date: 2026-11-10

## Context

Staging should be reproducible from source, and infrastructure choices should support learning relevant to the Azure deployment.

## Options

1. Use Bicep for Azure resource definitions.
2. Use Terraform for a cross-cloud workflow.
3. Create resources manually in the Azure portal.

## Proposed decision

Use Bicep to define Azure infrastructure.

## Consequences

The deployment definitions align closely with Azure and can be reviewed alongside application changes. The approach is Azure-specific; use of Terraform remains an option if cross-cloud portability becomes a real requirement. Document how database migrations are run and rolled back in the pipeline ADR or deployment documentation.
