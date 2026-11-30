# WP8 Azure Foundations Learning Guide

This guide explains the Azure environment built for Sugar Log in Work Package 8: what each resource does, how the private database was reached, why temporary Container Apps Jobs were used, how identity and permissions were arranged, what was verified, and what remains. It is a learning narrative that complements the command-by-command record in [`WP8-steps.md`](../work-packages/WP8-steps.md).

The work was collaborative. I helped plan the design, explain Azure concepts, draft Bicep and CLI examples, and diagnose command output. You made the project decisions, applied the changes, ran the commands and portal actions, and confirmed the results. This guide describes the work evidenced by the repository and the results you reported; it does not imply that you personally authored every line without assistance.

## 1. What WP8 delivered

WP8 turned the prototype's hosting plan into a deployed Azure development environment. The web app remains on Vercel; the API runs in Azure Container Apps; PostgreSQL Flexible Server stores application data in a private VNet. Bicep describes the Azure resources so the environment can be reviewed and recreated from code.

The key outcomes were:

- An Azure resource group for Sugar Log's development resources.
- A virtual network with separate delegated subnets for Container Apps and PostgreSQL, plus private DNS for the database.
- Azure Container Registry (ACR) for the API image.
- An Azure Container Apps environment and API app, with public HTTPS ingress to the API.
- A PostgreSQL Flexible Server with public network access disabled and Microsoft Entra authentication enabled.
- Managed identities and narrowly scoped role assignments for GitHub image publishing, ACR image pulls, API runtime access, and Key Vault access.
- Log Analytics ingestion for Container Apps console and system logs.
- Database bootstrap and EF migration work performed through temporary, manually triggered Container Apps Jobs inside the VNet.
- Verification of the API health endpoint, API authentication, private database connectivity, migrations, and an authenticated database-backed API request.
- A successful WP8 pull request and CI run, followed by a shutdown of the API app and PostgreSQL server while retaining the environment.

## 2. The architecture in one picture

```mermaid
flowchart LR
    Browser[Browser and Next.js web app on Vercel]
    Entra[Microsoft Entra External ID]
    API[Azure Container App API<br/>public HTTPS ingress]
    ACR[Azure Container Registry]
    RuntimeMI[API runtime managed identity]
    PullMI[ACR pull managed identity]
    Vault[Azure Key Vault]
    PG[PostgreSQL Flexible Server<br/>private access only]
    VNet[Azure VNet and private DNS]
    Job[Temporary Container Apps Jobs<br/>psql bootstrap and EF migration]
    Logs[Log Analytics workspace]
    GHA[GitHub Actions]
    PushMI[GitHub image-push managed identity<br/>federated with GitHub OIDC]

    Browser -->|Bearer access token| API
    Browser -->|Sign-in and token issuance| Entra
    API -->|Validate issuer, tenant and audience| Entra
    API -->|SQL over private VNet| PG
    API --> RuntimeMI
    RuntimeMI -->|Secret read permission| Vault
    PullMI -->|AcrPull| ACR
    API -->|Pull image using PullMI| ACR
    GHA -->|OIDC token exchange, no client secret| PushMI
    PushMI -->|AcrPush| ACR
    API --- VNet
    PG --- VNet
    Job --- VNet
    Job -->|Temporary admin SQL and migration SQL| PG
    API -->|Console and system logs| Logs
```

The important network distinction is that **the API is externally reachable, while PostgreSQL is not**. Container Apps uses the VNet for its infrastructure and outbound network path. The API's external ingress accepts HTTPS requests; PostgreSQL has `publicNetworkAccess` disabled and lives on a delegated subnet. A private DNS zone linked to the VNet resolves the PostgreSQL hostname for clients on that network. A laptop on the public internet therefore cannot connect directly to this database just by knowing its hostname. [Microsoft's PostgreSQL networking overview](https://learn.microsoft.com/en-us/azure/postgresql/security/security-firewall-rules) describes the private-access model.

## 3. The Azure resources and their jobs

| Resource | What it does in Sugar Log | Key choice made |
|---|---|---|
| `rg-sugarlog-dev-southafricanorth` | Groups the development resources so they can be found and managed together. | South Africa North was selected as the deployment region. |
| `vnet-sugarlog-dev-southafricanorth` | Provides the private IP network shared by the API environment and database. | Separate subnets are delegated to Container Apps and PostgreSQL. |
| `snet-container-apps` | Gives the Container Apps environment its VNet-integrated infrastructure subnet. | The environment is VNet-injected and externally reachable; `internal: false` allows public ingress. |
| `snet-postgresql` | Hosts the PostgreSQL Flexible Server private network integration. | Public network access is disabled. |
| Private DNS zone `sugarlog-dev.postgres.database.azure.com` | Lets clients in the linked VNet resolve the server's database hostname to its private route. | The zone is linked to the Sugar Log VNet. |
| `acrsugarlogdgf3tftv3flca` | Stores versioned Sugar Log API container images. | Basic SKU, built-in admin disabled, anonymous pulls disabled. |
| `cae-sugarlog-dev-southafricanorth` | The managed Container Apps environment boundary for the API app and temporary jobs. | Workload Profiles mode with a Consumption profile. |
| `ca-sugarlog-api-dev` | Runs the ASP.NET Core API image. | HTTPS ingress targets port 8080; health probes check `/health`; scale is configured from zero to three replicas. |
| `psql-sugarlog-dev-dgf3tftv3flca` | Stores Sugar Log's PostgreSQL databases. | PostgreSQL 16, Burstable B1ms, 32 GB Premium LRS storage, 7-day backup retention, HA disabled, geo-redundant backup disabled. |
| Key Vault `kvsugarlog...` | Holds sensitive settings for Azure workloads, such as the database secret when one is configured. | Azure RBAC, soft delete, purge protection, and a seven-day soft-delete retention window. |
| Log Analytics `log-sugarlog-dev-...` | Receives and queries API/container logs. | 30-day retention and a 1 GB/day ingestion cap. |
| Azure-managed `ME_...` resource group | Contains platform-managed infrastructure backing the VNet-integrated Container Apps environment, including networking resources. | It is service-managed; the load balancer and public IP are not stand-alone app resources to edit manually. |

These resource names describe the deployed development instance. The Bicep templates generate the environment-specific names and tags; the template files, rather than this table, are the source of truth for desired configuration.

## 4. How Bicep organized the infrastructure

### Entry points, modules, parameters, and outputs

The infrastructure is split into Bicep entry points and modules:

- `infra/bicep/main.bicep` is subscription-scoped. It creates the resource group and tags it.
- `infra/bicep/registry-foundation.bicep` deploys ACR on its own. This let the image registry be created and used before deploying the whole workload.
- `infra/bicep/workload.bicep` is resource-group-scoped. It calls modules for networking, ACR, PostgreSQL, Container Apps, Key Vault, and monitoring.
- `infra/bicep/modules/*.bicep` describe one part of the workload each.
- `infra/bicep/parameters/*.bicepparam` hold environment-specific, non-secret choices and refer to secrets through environment variables when needed.

A **parameter** lets a template accept an input such as environment name, region, image tag, identity ID, or secure password. A **module** packages a part of the template so the top-level workload file can compose it. An **output** publishes useful resource identifiers, names, hostnames, or IDs so another module or later command can use them. For example, the network module outputs subnet IDs; the Container Apps module consumes the API subnet ID.

The template is declarative: it describes the desired resources and settings, while Azure Resource Manager evaluates dependencies and applies changes. Bicep references such as `network.outputs.postgresqlSubnetId` create dependencies automatically. The resource group is created before the resource-group-scoped workload is deployed.

### The three validation/deployment commands

These commands do different jobs:

```bash
# Compile a Bicep source file and report syntax/type/linter diagnostics.
az bicep build --file infra/bicep/workload.bicep --stdout > /dev/null

# Preview the Azure changes the deployment would make; this does not deploy.
az deployment group what-if \
  --name sugarlog-dev-workload \
  --resource-group rg-sugarlog-dev-southafricanorth \
  --parameters infra/bicep/parameters/dev-workload.bicepparam

# Apply the declared workload resources.
az deployment group create \
  --name sugarlog-dev-workload \
  --resource-group rg-sugarlog-dev-southafricanorth \
  --parameters infra/bicep/parameters/dev-workload.bicepparam
```

`az bicep build` validates Bicep syntax and types locally. `what-if` asks Azure to compare the template with the current resource state and show predicted creates, changes, and deletions. `create` performs the deployment. A successful Bicep compile does not prove that Azure will accept the deployment, that the container will run, or that the API can reach its dependencies; those each need separate checks.

The first full workload `what-if` reported unexpected ACR property changes. The template was adjusted to represent the existing registry properties. The next preview showed the ACR as unchanged and no deletions, so the deployment was reviewed before being applied.

### Why the database password was an input even though the API uses managed identity

The PostgreSQL administrator password was a secure provisioning parameter for the server's local bootstrap administrator. It was not the intended API credential. The API later connects with a user-assigned managed identity and a PostgreSQL Entra principal. The secure Bicep parameter was supplied at deployment time through a shell environment variable; its value was not committed into the parameter file or printed in the command transcript.

Two deployment attempts exposed practical issues: the first had an unset password variable, and the next encountered a PostgreSQL Entra administrator operation while the new server was not yet accessible. The server subsequently reached `Ready`, and the workload deployment succeeded on retry. The lesson is to diagnose the failed child resource using deployment operations and check the resource state before repeatedly re-running the entire deployment.

## 5. Identities and permissions: four separate purposes

The phrase “managed identity” refers to an Entra identity that Azure manages, not to a database role or an all-powerful login. The identity requests a token; a target service still needs a role or permission that authorizes the requested action. Role assignments were scoped to the relevant resource wherever practical.

### A. GitHub Actions image-push identity

`id-gha-sugarlog-acr-push` is for GitHub Actions. It was assigned the `AcrPush` role at the ACR scope so the workflow can publish API images. GitHub uses OpenID Connect (OIDC) to obtain a short-lived identity token, and Azure has a federated credential that trusts a particular GitHub repository and WP8 feature-branch subject.

This avoids storing a long-lived Azure client secret in GitHub. The workflow requests an OIDC token, Azure validates the issuer/subject/audience against the federated credential, and the identity receives only the role's permissions at the registry. The federation created during WP8 was branch-specific; it is not automatically a general-purpose production deployment identity. [GitHub's OIDC guidance for Azure](https://docs.github.com/en/actions/security-for-github-actions/security-hardening-your-deployments/configuring-openid-connect-in-azure) covers the token exchange pattern.

The workflow used repository variables for non-secret identifiers such as the identity client ID, tenant ID, subscription ID, and registry name. These identifiers are configuration; the OIDC trust means no client secret value is required.

### B. Container App ACR-pull identity

`id-sugarlog-api-dev-acr` is attached to the API Container App for pulling a private image from ACR. It receives the registry's `AcrPull` role. This identity cannot publish images; it only pulls them. Container Apps supports managed-identity-based pulls from private ACR instead of using the ACR administrator username/password. [Microsoft's ACR image-pull guidance](https://learn.microsoft.com/en-us/azure/container-apps/managed-identity-image-pull) explains this pattern.

### C. API runtime identity

`id-sugarlog-api-dev-runtime` is attached to the running API. It has two distinct uses in this design:

1. It receives the Key Vault `Key Vault Secrets User` role at the vault scope, allowing the API to read the configured database secret.
2. It authenticates to PostgreSQL using Microsoft Entra and serves as the database login for the API.

The API identity was created as a PostgreSQL Entra principal. PostgreSQL requires a database principal and SQL grants in addition to Azure identity assignment. The principal was checked using PostgreSQL's `pgaadauth_list_principals(false)` function. Its object ID matched the Azure managed identity's `principalId`, which established that the role name mapped to the intended identity. The grants then allowed connection and the required application table operations.

### D. PostgreSQL Entra administrator

The configured Entra admin is a human administrator for bootstrap and administrative tasks. It was used to obtain a short-lived PostgreSQL access token for the temporary SQL jobs. It is not the application runtime identity and should not be used for routine API queries. Microsoft distinguishes the database's Entra administrator from ordinary Entra-authenticated users. [PostgreSQL Entra authentication guidance](https://learn.microsoft.com/en-us/azure/postgresql/security/security-entra-configure) describes the admin and user setup.

## 6. Why temporary Container Apps Jobs were used for PostgreSQL

### The network problem

PostgreSQL was deliberately deployed with `publicNetworkAccess: 'Disabled'`. A developer laptop outside the VNet cannot connect directly to the server. Opening the public firewall would have changed the security design and exposed a network path that the architecture did not need.

Instead, a short-lived, manually triggered Container Apps Job was run in the existing VNet-integrated Container Apps environment. Its container could reach PostgreSQL through the private VNet and DNS path because both workloads were within the same network. This is an intended private client path for one-time administrative work, not a permanent database tunnel or firewall workaround. Container Apps Jobs are designed for finite tasks that start manually, run, and exit. [Microsoft's Container Apps Jobs documentation](https://learn.microsoft.com/en-us/azure/container-apps/jobs) describes this use.

### Bootstrap job

The temporary `sugarlog-db-bootstrap` job used the `postgres:16-alpine` image, which includes `psql`. Its YAML configuration represented the `psql` command and arguments as an array. The initial `az containerapp job create` command failed locally because Azure CLI interpreted `psql` flags such as `-v` and `-c` as CLI options. The job was then configured using a temporary YAML file under `/tmp`, not checked into the repository.

The job was configured with a short-lived access token obtained for the PostgreSQL Entra administrator. The token was set as a Container Apps Job secret and referenced through the `PGPASSWORD` environment variable. The token was refreshed before the job run and not included in repository files or printed to the user-facing transcript. Tokens expire, so a later execution needs a fresh token.

The first SQL run reported that `id-sugarlog-api-dev-runtime` already existed. Because `ON_ERROR_STOP=1` stopped the `psql` command at that error, the following `GRANT CONNECT` did not execute. We inspected the existing principal list, compared its Entra object ID with the API identity's `principalId`, confirmed they matched, and then ran the grant separately. The grant succeeded. The job was deleted after bootstrap; its temporary YAML files were removed.

This sequence taught two important operational lessons:

- A SQL bootstrap script should be idempotent or should inspect state before creating a role again.
- A matching role name is not sufficient identity verification; compare the database principal's object ID with the Azure identity's principal ID before granting access.

### EF migration job

The database schema was created from the EF Core migrations in the repository. First, an idempotent SQL script was generated locally:

```bash
cd api
dotnet ef migrations script --idempotent \
  --project src/SugarLog.Infrastructure/SugarLog.Infrastructure.csproj \
  --startup-project src/SugarLog.Api/SugarLog.Api.csproj \
  --output /tmp/sugarlog-azure-migrations.sql
```

“Idempotent” means the script checks EF's migration history and applies migrations that are missing rather than blindly replaying every migration. The generated script itself did not connect to Azure; it was then executed by the temporary `sugarlog-db-migrate` job inside the VNet, using the same short-lived Entra administrator token pattern. It applied `InitialAccountSchema` and `AddPatientProfiles`. The job also granted the API role the required database, schema, and table permissions.

After both migration IDs appeared in `__EFMigrationsHistory`, the temporary job and local SQL/YAML files were deleted. The two jobs were finite administrative tools; they were not left running in the environment.

## 7. What was verified

The checks covered separate parts of the architecture rather than treating “deployment succeeded” as proof of everything:

1. **Infrastructure syntax:** all ten Bicep entry points and modules compiled with `az bicep build`.
2. **Deployment preview:** `what-if` was reviewed before resource creation; after aligning the existing ACR properties, it predicted no resource deletions.
3. **Container image build:** GitHub Actions built the .NET API image and published SHA and `dev` tags to ACR. Docker Desktop was not needed locally because the build ran on a GitHub-hosted runner.
4. **API startup and health:** the Container App revision reached `Running`; an HTTPS request to `/health` returned HTTP 200 and `Healthy`.
5. **Private database path:** the bootstrap job reached PostgreSQL from the VNet-integrated Container Apps environment.
6. **Database identity mapping:** the PostgreSQL service principal object ID matched the API runtime managed identity's principal ID.
7. **EF schema:** migration history contained `20261120143148_InitialAccountSchema` and `20261120152801_AddPatientProfiles`.
8. **API authorization and database use:** the local web app obtained an Entra access token and called the deployed API's authenticated `/api/me` endpoint. The database request succeeded, verifying the API's token validation, managed-identity database login, private VNet route, schema, and runtime permissions together.
9. **Logs:** the first Log Analytics query used the old `ContainerAppConsoleLogs_CL` table name and failed because that table was absent. The correct resource-specific table was `ContainerAppConsoleLogs`; it contained API startup messages. The query verified log ingestion, not the absence of every sensitive value in every possible log path.
10. **Test suite:** the developer reported all local API tests passed (55 total) and web unit tests, Playwright E2E tests, and lint passed. The WP8 pull request reported all six GitHub checks successful.

The workflow and resource names are in [`ci.yml`](../../.github/workflows/ci.yml), while the individual WP8 commands and outcomes are recorded in [`WP8-steps.md`](../work-packages/WP8-steps.md).

## 8. The CI and Azure image-publishing path

The existing GitHub Actions workflow does two related but different things:

- It runs .NET/API tests and PostgreSQL-backed tests, runs web unit/E2E tests and lint, and builds the API container.
- On the configured WP8 branch push, it requests a GitHub OIDC token, logs in to Azure, logs in to ACR, pushes a commit-SHA image tag plus a `dev` tag, and verifies that tags are present.

The image tag based on the commit SHA is useful because it identifies the exact source revision that was built. The mutable `dev` tag is convenient for development, but it can point to a newer image later. The Container App's ACR pull identity and the GitHub Actions push identity are separate, so a build pipeline cannot automatically use the app's runtime permissions.

WP8 did **not** finish the WP9 release pipeline. The WP9 plan still calls for complete PR checks, required branch protection, a main-to-staging deployment, a production approval and rollback process, published test/coverage results, and reasonable workflow caching/job separation. The branch-specific image push setup from WP8 is groundwork, not proof that staging or production deployment is automated.

## 9. Cost and shutdown decisions

The goal was to preserve deployed resources and configuration while reducing runtime spend when no development work was happening. The user explicitly chose **stop, not delete**.

- PostgreSQL Flexible Server compute was stopped. Azure reports that a stopped PostgreSQL server can automatically start again after seven days if it is not manually started. Storage and backup retention can still create charges while compute is stopped. [Microsoft's PostgreSQL stop guidance](https://learn.microsoft.com/en-us/azure/postgresql/configure-maintain/how-to-stop-server) describes this behavior.
- API ingress was first disabled to stop public requests. That was only a traffic control: it was not equivalent to stopping the Container App.
- The API Container App was subsequently stopped using the Container Apps stop operation from the Azure Portal's Cloud Shell. The environment and resource configuration were retained so it can be started again when needed.
- The Container Apps managed environment, ACR, Key Vault, Log Analytics, network, DNS, and storage are not all governed by the API app's stop state. Some can continue to incur charges even when the API and database compute are stopped. The Portal Cost Analysis check was completed, but this guide does not record dollar amounts because none were supplied in the project notes.

To resume the deployed API path later, start PostgreSQL, start the Container App, and restore the intended ingress configuration. Then verify the API health endpoint and an authenticated database-backed request. A stopped server/app retains configuration; it does not deploy later code by itself. New API code still needs a new image and a deployment/revision update.

## 10. What is still pending

- **PostgreSQL restore drill:** perform a point-in-time restore to a separately named temporary server, verify the restored database and EF migration history, record the result, and stop the temporary server afterward. Do not overwrite or delete the original server as part of the drill. This has been recorded in [`docs/follow-ups/README.md`](../follow-ups/README.md).
- **WP9 pipeline:** finish the PR checks and release flow described in the sprint plan. A new branch, `feature/wp9-deployment-pipeline`, has been created for this work.
- **Review the ASP.NET Core Data Protection warning** if the API later depends on cookie-based protected state. Logs showed the container's Data Protection keys were stored in a non-persistent container directory.

## 11. A concise portfolio explanation

> I provisioned a VNet-integrated Azure development environment for a .NET API and PostgreSQL backend using modular Bicep. I kept PostgreSQL private, connected the API through Container Apps networking, and used managed identities for ACR pulls, Key Vault reads, and PostgreSQL Entra authentication. I federated GitHub Actions to Azure with OIDC so the container build could publish to ACR without a stored Azure client secret. Because my laptop could not reach the private database, I ran short-lived Container Apps Jobs inside the VNet to create/verify the API database principal and apply EF migrations, then deleted those jobs. I verified health, logs, migrations, and an authenticated database-backed request, and stopped the API and database compute when finished while retaining the environment.

If asked to explain the database-access step, the short version is: **the server was private by design; the job ran inside the connected Azure network, used a short-lived Entra token for a one-time SQL task, and was deleted when that task finished.**

## 12. Questions to practice until you can explain them without notes

1. What changes when PostgreSQL has `publicNetworkAccess: Disabled`?
2. What does the private DNS zone do, and why must it be linked to the VNet?
3. Why are `AcrPush` and `AcrPull` assigned to different identities?
4. How does GitHub OIDC remove the need for a long-lived Azure client secret?
5. What is the difference between an Azure role assignment and a PostgreSQL `GRANT`?
6. Why did the app need both a PostgreSQL Entra principal and table permissions?
7. What does an idempotent EF migration script protect against?
8. Why did disabling ingress not stop the API app?
9. Which resources can continue to cost money after the API and PostgreSQL compute are stopped?
10. What did the successful `/api/me` call prove that the `/health` response alone could not prove?

## Official references

- [Bicep modules](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/modules)
- [Azure Database for PostgreSQL networking](https://learn.microsoft.com/en-us/azure/postgresql/security/security-firewall-rules)
- [Configure Microsoft Entra authentication for PostgreSQL](https://learn.microsoft.com/en-us/azure/postgresql/security/security-entra-configure)
- [Connect to PostgreSQL using managed identity](https://learn.microsoft.com/en-us/azure/postgresql/security/security-connect-with-managed-identity)
- [Container Apps Jobs](https://learn.microsoft.com/en-us/azure/container-apps/jobs)
- [Container Apps pull from ACR using managed identity](https://learn.microsoft.com/en-us/azure/container-apps/managed-identity-image-pull)
- [GitHub Actions OIDC with Azure](https://docs.github.com/en/actions/security-for-github-actions/security-hardening-your-deployments/configuring-openid-connect-in-azure)
- [PostgreSQL Flexible Server stop behavior](https://learn.microsoft.com/en-us/azure/postgresql/configure-maintain/how-to-stop-server)
