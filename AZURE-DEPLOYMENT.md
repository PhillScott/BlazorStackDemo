# Azure App Service deployment

The Azure DevOps pipeline in `azure-pipelines.yml` builds the solution, runs the xUnit tests, publishes the Blazor app, provisions Azure resources from `infra/main.bicep`, and deploys the package to Linux App Service.

## One-time setup

1. Push this repository to Azure Repos and create a pipeline using `azure-pipelines.yml`.
2. In the Azure portal, create the resource group (for example `rg-blazor-stack-demo`) in the region you plan to use. In Azure DevOps, create an **Azure Resource Manager** service connection using **workload identity federation**, scoped to that resource group, and grant it **Contributor** access there. The pipeline creates and updates the App Service plan and app inside this existing group; it does not need subscription-wide Contributor access.
3. Edit the pipeline variables at the top of `azure-pipelines.yml`:
   - `azureServiceConnection`: the service connection name.
   - `appServiceName`: a globally unique App Service name (lowercase letters, numbers, and hyphens).
   - `resourceGroupName`: the existing resource group the pipeline will use.
   - `location`: an Azure region, for example `uksouth`.
4. Ensure the pipeline is allowed to use the service connection, then queue a run from `main`.

The deploy stage runs only after the build and tests pass. Each successful run applies the Bicep template (creating or updating the App Service resources) and deploys the new package. The app uses HTTPS, disables FTP, enables WebSockets for Blazor Interactive Server, and configures the .NET 10 Linux runtime.

## Cost and data notes

The template uses a **Basic B1** Linux App Service plan, which is billable while provisioned. Review current regional pricing before running the pipeline. Remove the resource group from the Azure portal or with `az group delete` when the demo is no longer needed.

The demo stores SQLite data under `/home/data`, which is persistent App Service storage for this single-instance demo. SQLite on local App Service storage is not intended for multi-instance scale-out or production business data; use Azure SQL or another managed database for that scenario. Do not put real customer information in this demo.

The app demonstrates an engineering workspace with a support queue, a development backlog, and reporting pages backed by fictional data. Support ticket follow-up notes are role-protected. On upgrade, the database migration archives the previous booking and incident tables as `LegacyBookings` and `LegacyIncidents`; those tables are not used by the demo.

The template disables email-confirmation requirements because the demo uses a no-op email sender. This permits self-registration, but new accounts receive only the `SupportAgent` role; do not use this public registration configuration for a production deployment. There is no demo Supervisor account provisioned by this pipeline.

The pipeline uses xUnit via `dotnet test`; failed tests block deployment and TRX results are published to the Azure DevOps run.
