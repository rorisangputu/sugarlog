# Work Package 8 Progress Log

This log records the decisions, implementation steps, commands, and outcomes for the Azure foundations and infrastructure-as-code work in WP8. Commands are recorded as run or confirmed by the developer. Azure resources are not considered deployed unless a step explicitly says so.

## Completed steps

### 1. Accepted the Bicep infrastructure decision

Changed only the status of ADR-006 from `Draft` to `Accepted`, confirming Bicep as the infrastructure-as-code tool for this project.

### 2. Added the initial Bicep resource-group template

Created `infra/bicep/main.bicep` and `infra/bicep/parameters/dev.bicepparam`. The subscription-scope template defines the development resource group in South Africa North and applies application, environment, and management tags.

### 3. Built the Bicep template and parameter file

Compiled both files locally. Azure CLI emitted a warning that it was using its managed Bicep binary; both build commands completed successfully.

```bash
az bicep build --file infra/bicep/main.bicep --stdout > /dev/null
az bicep build-params --file infra/bicep/parameters/dev.bicepparam --stdout > /dev/null
```

### 4. Confirmed the Azure subscription is enabled

Checked the selected Azure CLI subscription context before previewing a subscription-scope deployment.

```bash
az account show --query "{subscription:name,state:state}" --output table
```

The developer confirmed the subscription state was `Enabled`.

### 5. Previewed the resource-group deployment with what-if

Ran a subscription-scope what-if to review the planned resource-group change before deployment. The first invocation supplied both `--template-file` and an `@`-prefixed `.bicepparam` file, which Azure CLI rejected because the parameter file already contains a `using` reference. The corrected command completed successfully.

```bash
az deployment sub what-if \
  --name sugarlog-dev-foundation \
  --location southafricanorth \
  --parameters infra/bicep/parameters/dev.bicepparam
```

The preview reported `Resource changes: 1 to create`: `rg-sugarlog-dev-southafricanorth` in `southafricanorth`, with the `application`, `environment`, and `managedBy` tags shown above. The subscription identifier is intentionally omitted from this project log. No Azure resources were deployed in this step.

### 6. Deployed the development resource group

Deployed the subscription-scope Bicep template using the development parameter file. Azure reported `provisioningState: Succeeded` and returned the resource group outputs. The deployment used incremental mode and created `rg-sugarlog-dev-southafricanorth` in `southafricanorth`. Subscription and deployment identifiers are intentionally omitted from this project log.

```bash
az deployment sub create \
  --name sugarlog-dev-foundation \
  --location southafricanorth \
  --parameters infra/bicep/parameters/dev.bicepparam
```

The resource group is now present in Azure. No application, database, or monitoring resources have been deployed yet.

### 7. Set the current Azure cost constraint

The developer wants to avoid Azure charges while the project is inactive. For now, keep only the resource-group container in Azure; authoring, compiling, linting, and previewing Bicep can continue locally. Do not deploy app hosting, database, monitoring, or other potentially billable services until their cost has been reviewed and the developer chooses to proceed.

### 8. Assessed stopping services as a cost-control option

Reviewed Azure's documented stop and billing behavior. Stopping an App Service app does not stop charges for its paid App Service plan. Stopping PostgreSQL Flexible Server stops compute charges, but provisioned storage and some backup storage can still be billed; the server also automatically starts after seven days. Therefore, stop/start alone does not guarantee zero cost. This assessment is not an authorization to deploy paid services.

- [App Service cost management](https://learn.microsoft.com/en-us/azure/app-service/overview-manage-costs)
- [PostgreSQL Flexible Server pricing](https://azure.microsoft.com/en-us/pricing/details/postgresql/flexible-server/)
- [PostgreSQL Flexible Server stop behavior](https://learn.microsoft.com/en-us/azure/postgresql/configure-maintain/how-to-stop-server)

### 9. Checked whether the web app can build as a static export

Added `output: "export"` to `web/next.config.ts` as a local feasibility check for static hosting. `npm run build` compiled the app and passed TypeScript, but static page-data collection failed for `/manifest.webmanifest` because the manifest route needs an explicit static route setting. No hosting resource was created; this check is still in progress.

```bash
# Run from web/
npm run build
```

The first suggested fix, exporting `dynamic = "force-static"` from `web/src/app/manifest.ts`, also failed: Next.js 16.4.6 reports that route segment config `dynamic` is incompatible with the project's `cacheComponents: true` setting. The generated TypeScript manifest approach is being replaced with Next.js's static `manifest.webmanifest` metadata file format instead.

Replacing it with the static manifest file fixed manifest generation: the next `npm run build` compiled, passed TypeScript, collected page data, and generated all six static pages. Final optimization then failed with `Invariant: PPR cannot be enabled in export mode`. In Next.js 16, `cacheComponents: true` controls PPR, and the project also explicitly enables `partialPrefetching`. The developer chose Vercel for the Next.js frontend instead of changing the app to fit static export, and reverted the static-export experiment. The feasibility check was stopped; no Azure web-hosting resource was deployed.

Vercel is a strong native option for Next.js and provides automatic Git deployments, but its free Hobby plan is restricted to personal, non-commercial use. Confirm the project/deployment fits those terms and review plan limits before publishing it for external users.

- [Vercel: Next.js deployments](https://vercel.com/docs/frameworks/full-stack/nextjs)
- [Vercel Hobby plan terms and limits](https://vercel.com/docs/plans/hobby)

### 10. Selected the application hosting split

Confirmed the planned hosting choices: Vercel for the Next.js frontend, Azure Container Apps for the .NET API, and Azure Database for PostgreSQL Flexible Server for the database. The static-export investigation was stopped; the Next.js app will use its standard Vercel-compatible runtime. This records an architecture decision only: no API, database, or frontend hosting service was deployed as part of this step.

### 11. Added the workload entrypoint and private network foundation

Created the resource-group-scoped `infra/bicep/workload.bicep`, `infra/bicep/modules/network.bicep`, and `infra/bicep/parameters/dev-workload.bicepparam`. The network module defines a VNet, a delegated Container Apps subnet, a delegated PostgreSQL subnet, and a private DNS zone linked to the VNet. Both the workload template and its parameter file compiled successfully. These commands validate syntax only; no resources were deployed.

```bash
az bicep build --file infra/bicep/workload.bicep --stdout > /dev/null
az bicep build-params --file infra/bicep/parameters/dev-workload.bicepparam --stdout > /dev/null
```

### 12. Added the Azure Container Registry module

Added the ACR module to the workload template, using a deterministic registry name derived from the subscription and environment. The registry uses the Basic SKU, disables the built-in admin account and anonymous pulls, and exposes its ID, name, and login server as outputs for the future Container Apps module. Both Bicep compilation commands succeeded. No registry was deployed.

```bash
az bicep build --file infra/bicep/workload.bicep --stdout > /dev/null
az bicep build-params --file infra/bicep/parameters/dev-workload.bicepparam --stdout > /dev/null
```

### 13. Added the PostgreSQL Flexible Server module

Added the PostgreSQL Flexible Server and database resources to the workload template, using the delegated private subnet and private DNS zone from the network module. The administrator password is a secure Bicep parameter and is intentionally absent from the committed development parameter file. The developer confirmed the workload template compiled successfully. The parameter file reports the expected missing secure-password assignment warning; no database or other resources were deployed.

### 14. Added the Container Apps managed environment

Added the Container Apps managed environment to the resource-group workload template, connected to the dedicated VNet subnet and configured for the Workload Profiles environment with the Consumption profile and external networking. The developer confirmed the template was completed and compiled. No Container Apps resources were deployed.

### 15. Added the API Container App module

Added the API Container App with a user-assigned managed identity for authenticated pulls from ACR, external HTTPS ingress targeting port 8080, health probes, and scale settings from zero to three replicas. Bicep does not support decimal numeric literals, so the CPU value is expressed with `any('0.5')`, following the documented Bicep pattern. The developer confirmed the template compiled. No resources were deployed.

### 16. Added API container build files

Added a multi-stage .NET 10 Dockerfile and `.dockerignore` under `api/`. The developer does not have Docker Desktop, so the image was not built locally; image building and publishing will be handled later through the pipeline. No Azure resources were deployed.

### 17. Made the API's CORS origin configurable

Changed the API to load its allowed origins from `Cors:AllowedOrigins` and fail fast when the setting is empty. Added `http://localhost:3000` to the local `appsettings.json`; the deployed frontend origin will be supplied through Container Apps configuration later. Reviewed the updated C# and JSON files; no Azure resources were deployed.

### 18. Wired API runtime configuration into Container Apps

Added Bicep parameters for the frontend origin and Entra settings, and passed them through to the API Container App as environment variables. Added the PostgreSQL connection URL as a secure parameter and referenced it through a Container Apps secret. The developer confirmed `az bicep build` completed without errors; the command redirected generated template output to `/dev/null`, so no output was expected. A prior hardcoded-environment-URL linter warning no longer appeared after making the Entra authority configurable. No Azure resources were deployed.

### 19. Validated the API container build in GitHub Actions

Added a no-push container build job to the existing CI workflow. The developer confirmed the container build passed on a GitHub-hosted runner. This validates the Dockerfile without Docker Desktop and without deploying or publishing to Azure.

### 20. Added a standalone ACR deployment entrypoint

Added `infra/bicep/registry-foundation.bicep` and `infra/bicep/parameters/dev-registry.bicepparam` so ACR can be previewed and deployed independently of PostgreSQL and Container Apps. The developer confirmed both Bicep files compiled successfully. No Azure resources were deployed.

### 21. Previewed standalone ACR deployment

Ran a resource-group What-If with the standalone registry parameter file. It reported exactly one resource to create: an ACR Basic registry in South Africa North, with the admin account and anonymous pulls disabled. Public network access is enabled so hosted CI and the app can reach the authenticated registry. No other workload resources were in the preview, and nothing was deployed.

### 22. Deployed the development ACR

Deployed the standalone registry entrypoint to `rg-sugarlog-dev-southafricanorth`. Azure reported `provisioningState: Succeeded` and returned the registry login server `acrsugarlogdgf3tftv3flca.azurecr.io`. This deployment created the registry only; PostgreSQL and Container Apps remain undeployed.

### 23. Created the GitHub Actions registry-push identity

Registered the `Microsoft.ManagedIdentity` resource provider, created a dedicated user-assigned identity for GitHub Actions, and granted it the `AcrPush` role scoped to the dev ACR. The identity is separate from the Container App's ACR-pull identity and has no client secret; GitHub OIDC trust is recorded in the next step.

### 24. Federated GitHub Actions with Azure

Added a federated identity credential to the GitHub Actions user-assigned identity. It trusts the immutable OIDC subject for the `feature/wp8-azure-foundations` branch of `rorisangputu/sugarlog`, using GitHub's token issuer and the Azure token-exchange audience. Azure confirmed the credential was created.

```bash
az identity federated-credential create \
  --name github-feature-wp8 \
  --identity-name id-gha-sugarlog-acr-push \
  --resource-group rg-sugarlog-dev-southafricanorth \
  --issuer https://token.actions.githubusercontent.com \
  --subject 'repo:rorisangputu@84104112/sugarlog@1452584482:ref:refs/heads/feature/wp8-azure-foundations' \
  --audiences api://AzureADTokenExchange
```

### 25. Published the API image to ACR from GitHub Actions

Configured repository variables for Azure OIDC and the ACR name, then updated the container workflow to request a GitHub OIDC token, log in to Azure and ACR, and publish only on pushes to `feature/wp8-azure-foundations`. The developer confirmed the workflow passed and the Docker build summary reported a completed 42-second build with both the commit-SHA tag and the mutable `dev` tag pushed to `acrsugarlogdgf3tftv3flca.azurecr.io/sugarlog-api`.

### 26. Added the Key Vault foundation module

Added `infra/bicep/modules/key-vault.bicep` and wired it into `infra/bicep/workload.bicep`. The vault is configured for Azure RBAC, soft delete, a seven-day retention window, and purge protection. The developer confirmed the step was completed; no Azure resources were deployed.

### 27. Connected the API runtime identity to Key Vault

Added a separate user-assigned runtime identity for the API, granted it the `Key Vault Secrets User` role scoped to the vault, and changed the Container App's PostgreSQL secret from a deployment-supplied value to a Key Vault reference. The developer confirmed the Bicep compiled successfully. The Key Vault secret must be populated before deploying the Container App; no Azure resources were deployed.

### 28. Declared PostgreSQL's minimum TLS version

Added a PostgreSQL server configuration resource that explicitly sets `ssl_min_protocol_version` to `TLSv1.2`. The developer confirmed the Bicep compiled successfully. This pins the transport-security setting in IaC; no database was deployed.

### 29. Enabled PostgreSQL Microsoft Entra authentication

Configured the PostgreSQL server for Microsoft Entra authentication while retaining password authentication for the bootstrap administrator. Added a parameterized development Entra administrator, with its object ID and principal name read from local environment variables rather than committed in the parameter file. The developer confirmed this step was completed; no database was deployed.

### 30. Wired the API for PostgreSQL managed identity authentication

Changed the Container App configuration to provide non-secret PostgreSQL connection details and the API runtime identity's client ID. Updated the API startup to support Npgsql's periodic Entra token provider when managed identity is enabled, while retaining the password-based URL parser for local development. The developer confirmed both Bicep compilation and `dotnet build` succeeded. No Azure resources were deployed.

### 31. Prepared the API database-role SQL

Added `infra/sql/postgresql/001-create-api-runtime-role.sql` to create the API runtime identity as a PostgreSQL principal and grant it application data permissions. The script is staged for use after the private database and EF schema exist; it has not been run because the database has not been deployed.

### 32. Added Container Apps log monitoring

Added a Log Analytics workspace with 30-day retention and a 1 GB/day ingestion cap, configured the Container Apps environment to send logs to Azure Monitor, and routed console and system log categories to the workspace. The developer confirmed both Bicep builds completed without diagnostics after moving the workspace SKU into its `properties` block. The monitoring resources have not been deployed.

### 33. Previewed the full development workload

Ran a resource-group What-If for `workload.bicep`. Azure predicted 16 resources to create, one modification to the existing ACR, and one ignored managed identity; it reported no deletions. The ACR diff lists omitted/default properties (`dataEndpointEnabled`, encryption status, task network bypass, and role-assignment mode), so that drift is being reviewed before any deployment. No resources were deployed.

### 34. Rechecked the workload after aligning ACR properties

Reran the development workload What-If after explicitly declaring the existing ACR's current default properties. Azure reported 16 resources to create, one no-change ACR, and one ignored GitHub Actions identity, with no deletions. This is still a preview only; no workload resources were deployed.

### 35. Committed and pushed the WP8 workload and API changes

Committed and pushed `feat(wp8): add Azure workload foundations` to `feature/wp8-azure-foundations` (commit `45499ac1d240a821abd8d3e2edf3fa62add5045b`). The branch is clean and synchronized with its origin; the corresponding GitHub Actions image-publish result is pending confirmation.

### 36. Previewed the workload with the current API image

Reran the development What-If using the commit-SHA image tag `45499ac1d240a821abd8d3e2edf3fa62add5045b`. Azure again reported 16 resources to create, the ACR as no change, the existing GitHub Actions identity as ignored, and no deletions. This remains a preview only; no workload resources were deployed.

### 37. Confirmed the API image is published

The developer confirmed the GitHub Actions `CI` workflow succeeded for the workload commit and that ACR contains the corresponding `sugarlog-api:45499ac1d240a821abd8d3e2edf3fa62add5045b` tag. The image is ready for the Container App deployment; the dev workload is still undeployed.

### 38. Attempted the dev workload deployment

Started `az deployment group create` for `sugarlog-dev-workload`. The deployment failed because PostgreSQL received an empty `AdministratorLoginPassword` value (`MissingRequiredParameter`). Azure may have completed some other resources before the failure, so inspect deployment operations before retrying. Do not record the workload as deployed until the failed input is corrected and deployment succeeds.

### 39. Confirmed the local password variable was absent

Checked `SUGARLOG_PG_ADMIN_PASSWORD` in the deployment terminal without printing its contents; it was missing or empty. The Bicep parameter file reads this value from the process environment, so it must be set in this shell before retrying. No password value was displayed or added to the repository.

### 40. Inspected the failed deployment operation

Queried the failed resource-group deployment operations. The failed child deployment is `postgresql-dev`, and its status confirms the missing PostgreSQL administrator password. This identifies the failure but does not establish which other workload resources completed; inspect the resource group before retrying.

### 41. Rechecked the password and resource group

The developer confirmed `SUGARLOG_PG_ADMIN_PASSWORD` is now non-empty in the deployment terminal. `az resource list` returned no rows for the workload resource group, which conflicts with the previously verified ACR in that group. Verify the current Azure subscription and registry state before retrying; the workload deployment has not yet been confirmed successful.

### 42. Verified the active subscription and ACR

Confirmed the active subscription is `Azure subscription 1` and `az acr show` finds `acrsugarlogdgf3tftv3flca` in `rg-sugarlog-dev-southafricanorth`. This confirms the deployment target and existing registry; the earlier empty `az resource list` result remains unexplained. The password is set, so the workload deployment can be retried.

### 43. Retried the dev workload deployment

Retried `az deployment group create` after setting the PostgreSQL admin password. The PostgreSQL child deployment now fails while adding the Microsoft Entra administrator: Azure reports `AadAuthOperationCannotBePerformedWhenServerIsNotAccessible` for `psql-sugarlog-dev-dgf3tftv3flca`. Inspect the server's current provisioning state and deployment operations before changing the template or retrying. Other workload resources may have completed.

### 44. Checked the PostgreSQL server state

Queried `psql-sugarlog-dev-dgf3tftv3flca` with `az postgres flexible-server show`; Azure reports `state: Ready` and returns its FQDN. The server was created by the failed workload deployment and is now available, while the Entra administrator operation remains to be completed. Since the server is running, it can incur charges.

### 45. Deployed the development workload successfully

Reran `az deployment group create` with `SUGARLOG_PG_ADMIN_PASSWORD` set. The resource-group deployment reports `provisioningState: Succeeded` and returns outputs for the API Container App, Container Apps environment, PostgreSQL server/database, Key Vault, VNet/subnets, and Log Analytics workspace. Next verify the Container App revision and HTTP health endpoint. PostgreSQL is running and billable.

### 46. Confirmed the API Container App revision is running

Queried `ca-sugarlog-api-dev` with `az containerapp show`. Azure reports `provisioningState: Succeeded`, `runningStatus: Running`, and the latest revision `ca-sugarlog-api-dev--emwi5li` is ready. Its ingress hostname is `ca-sugarlog-api-dev.lemonstone-edcbdf50.southafricanorth.azurecontainerapps.io`. Next make an HTTPS request to `/health`.

### 47. Confirmed the deployed API health endpoint responds

Sent an HTTPS request to the Container App's `/health` endpoint. It returned `HTTP/2 200` with body `Healthy`, confirming public ingress reaches the running API. This is an application health check only; PostgreSQL connectivity and API database permissions are still unverified.

### 48. Identified the Container Apps managed resource group

Explained that Azure created the `ME_...` resource group for infrastructure backing the external, VNet-injected Container Apps environment. Its load balancer and public IP support inbound traffic to the API; these are platform-managed resources and should not be edited directly. The API is publicly reachable by design (`external: true`), while PostgreSQL has public network access disabled. See [Microsoft's Container Apps networking guidance](https://learn.microsoft.com/en-us/azure/container-apps/custom-virtual-networks).

### 49. Confirmed the PostgreSQL Microsoft Entra administrator

Ran `az postgres flexible-server microsoft-entra-admin list` and confirmed the configured Entra user administrator is present on `psql-sugarlog-dev-dgf3tftv3flca`. The next step is to create the API runtime principal and verify database connectivity from a client inside the VNet; the developer's laptop cannot directly reach this private server.

### 50. Prepared a short-lived PostgreSQL Entra access token

Retrieved the configured Entra administrator UPN and an Azure Database for PostgreSQL access token into local shell variables without printing either value. This is preparation for a temporary Container Apps job; no token or SQL was sent to Azure and no database changes were made in this step.

### 51. Corrected the temporary job argument-passing approach

The first `az containerapp job create` attempt was rejected by Azure CLI argument parsing because the PostgreSQL client's `-v` and `-c` options were interpreted as Azure CLI options. The request failed locally before creating the job, and no database changes occurred. Use a temporary YAML configuration so the `psql` arguments are represented as an explicit array; keep the short-lived token file outside the repository and remove it after job creation.

### 52. Created the temporary PostgreSQL bootstrap job

Created the manual `sugarlog-db-bootstrap` Container Apps Job in the existing VNet-injected `cae-sugarlog-dev-southafricanorth` environment. Its `postgres:16-alpine` container has the administrator access token as a job secret and is configured to create the API runtime principal and grant it `CONNECT` on `sugarlog`. Job provisioning succeeded; the job has not yet been started, so no SQL has run.

### 53. Confirmed the bootstrap job's private-network path

Clarified that the temporary job is not opening or bypassing PostgreSQL's private access. It runs in the VNet-injected Container Apps environment on the `snet-container-apps` subnet; PostgreSQL is on `snet-postgresql` in the same VNet, and the private DNS zone is linked to that VNet. Microsoft documents that apps on different subnets of the same VNet can reach a private-access PostgreSQL server. This is the intended private client path; actual connectivity is not confirmed until the job runs.

### 54. Ran the bootstrap job and confirmed private database reachability

Started `sugarlog-db-bootstrap` after refreshing its Entra access-token secret. The job connected to PostgreSQL and reached `pgaadauth_create_principal`, confirming the VNet/private-DNS path works. PostgreSQL returned `role "id-sugarlog-api-dev-runtime" already exists`; because `ON_ERROR_STOP=1` is set, the following `GRANT CONNECT` did not run. Inspect the existing role's Entra mapping before applying grants. The temporary job and its secret still exist and must be deleted after bootstrap verification.

### 55. Inspected the existing PostgreSQL Entra principal

Ran `pgaadauth_list_principals(false)` from the temporary private-network job. It shows `id-sugarlog-api-dev-runtime` is already a service principal in the expected tenant, with Entra object ID `4b3da7de-7211-4954-b0ce-abdfe3b74d2c`; `CONNECT` has not yet been granted. Next compare that object ID with the API runtime managed identity before granting access.

### 56. Matched the PostgreSQL principal to the API managed identity

Queried `az identity show` for `id-sugarlog-api-dev-runtime`. Its `principalId` is `4b3da7de-7211-4954-b0ce-abdfe3b74d2c`, matching the object ID returned by PostgreSQL. This confirms the existing database role represents the API runtime identity; it is now safe to grant that role `CONNECT` on `sugarlog`.

### 57. Granted the API runtime role database connection access

Refreshed the PostgreSQL Entra administrator token and ran `GRANT CONNECT ON DATABASE sugarlog TO "id-sugarlog-api-dev-runtime"` from the temporary Container Apps job in the VNet. The job returned `GRANT`, confirming the permission statement succeeded. This grants database-level connection permission only; schema and table permissions remain for after migrations create those objects.

### 58. Removed the temporary database bootstrap job

Deleted the `sugarlog-db-bootstrap` Container Apps Job and removed the local inspection and grant YAML files from `/tmp`. This removes the temporary job configuration and its stored short-lived administrator token; no long-running bootstrap job remains.

### 59. Verified deployed database backup and monitoring settings

Queried the live PostgreSQL server and Log Analytics workspace. PostgreSQL is `Ready`, uses private access (`publicNetworkAccess: Disabled`), has seven-day backup retention with geo-redundant backup disabled, and has high availability disabled; storage is 32 GiB Premium LRS on the `Standard_B1ms` Burstable tier. The workspace `log-sugarlog-dev-hv4pu34jsrsy6` has 30-day retention and a 1 GB/day ingestion quota. These values match the development configuration; actual log ingestion and a backup restore have not been verified.

### 60. Identified the Container Apps log-table naming mismatch

The first Log Analytics query failed because `ContainerAppConsoleLogs_CL` does not exist in the workspace. Reviewed the deployed Bicep: the Container Apps environment uses the `azure-monitor` logging destination and a diagnostic setting for console and system categories. Azure Monitor writes to resource-specific tables `ContainerAppConsoleLogs` and `ContainerAppSystemLogs` (without `_CL`); the failed query used the legacy Log Analytics table name, so this result does not establish that log routing is broken. Query the resource-specific console table next.

### 61. Confirmed API console logs are ingested

Queried `ContainerAppConsoleLogs` and found API startup messages in the Log Analytics workspace, confirming console-log routing works. The logs also include ASP.NET Core Data Protection warnings that generated keys are stored inside the container and may not persist after it is destroyed; review this if the application relies on Data Protection-backed cookies or other protected state. The query returned no application health values or phone numbers.

### 62. Generated the Azure EF migration script

Ran `dotnet ef migrations script --idempotent` locally and wrote the result to `/tmp/sugarlog-azure-migrations.sql`. The generated script is 126 lines (4,465 bytes) and contains the two existing EF migrations; script generation did not connect to Azure or change the database. The next step is to apply it from a temporary Container Apps Job on the VNet, then grant the API runtime identity permissions on the resulting application tables.

### 63. Applied EF migrations and granted API table permissions

Ran the idempotent migration script through the temporary `sugarlog-db-migrate` Container Apps Job inside the VNet, authenticating with a short-lived Microsoft Entra administrator token. The job completed both migrations (`InitialAccountSchema` and `AddPatientProfiles`), granted the API runtime role `CONNECT` and schema `USAGE`, and granted `SELECT`, `INSERT`, `UPDATE`, and `DELETE` on `Users`, `UserIdentities`, `PatientProfiles`, and `Readings`. The migration history query returned both migration IDs. Next invoke the authenticated `/api/me` endpoint from the web client to verify the API's managed-identity connection and user-identity read/write path end to end; then delete the temporary job and local files.

### 64. Verified an authenticated API database request end to end

Used the local web app configured to call the deployed Azure API and invoked the authenticated `/api/me` endpoint. The database request succeeded, confirming the API's Entra authentication, VNet path to private PostgreSQL, managed-identity database login, migrated schema, and runtime table permissions work together for user-identity resolution.

### 65. Deleted the temporary database migration job

Deleted the `sugarlog-db-migrate` Container Apps Job after the migrations and grants succeeded. Confirmed `/tmp/sugarlog-db-migrate.yaml` and `/tmp/sugarlog-azure-migrations.sql` are removed. The temporary `ApiDatabaseCheck` web component remains in the working tree and should be removed before the WP8 commit.

### 66. Removed the temporary API database verification widget

Confirmed the `ApiDatabaseCheck` component and its references are absent from `web/src`. The one-off UI used to verify the authenticated database-backed request is no longer part of the product code. Run final API, web, and Bicep checks before committing the updated progress log.

### 67. Passed API and web checks; prepared a portable Bicep check

The developer confirmed the final API and web checks passed. The Bicep loop did not execute because `rg` is unavailable in the local terminal; `git diff --check` completed and `git status` showed only the WP8 progress log modified. Repeat the Bicep build loop using the system `find` command before committing.

### 68. Compiled all Bicep templates and modules

Used `find` to enumerate the Bicep files because `ripgrep` is not installed in the developer's shell. `az bicep build --stdout` completed without errors for all ten files: the three entrypoints and seven modules. Together with the passing API and web checks, the WP8 validation pass is complete.

## Next

API health, console-log ingestion, EF schema migrations, API runtime table permissions, an authenticated database-backed API request, final API/web checks, and compilation of all Bicep files are confirmed. The temporary migration job, SQL/YAML files, and verification widget are removed. Commit the WP8 progress log. No restore drill has been run. Review the Data Protection warning if protected cookies/state are introduced, then decide whether to stop or retain the deployed development services. PostgreSQL and the external Container Apps environment can incur charges while deployed.
