# Azure App Service deployment

The Azure DevOps pipeline in `azure-pipelines.yml` builds the solution, runs the xUnit tests, publishes the Blazor app, configures the existing Linux App Service, deploys the package, and checks its `/health` endpoint. It does not create or resize an App Service plan.

## Existing App Service setup

1. Create an Azure DevOps pipeline for this repository using `azure-pipelines.yml`.
2. In Azure DevOps, create an **Azure Resource Manager** service connection using workload identity federation. Give it permission to configure and deploy to the existing App Service.
3. Set `azureServiceConnection`, `appServiceName`, and `resourceGroupName` at the top of `azure-pipelines.yml` to the service connection and existing resource. The checked-in values target the `blazerdemo` app in `blazerdemo_group`.
4. Ensure the pipeline is allowed to use the service connection, then queue a run from `main`.

The existing App Service must use Linux with the .NET 10 runtime. The pipeline sets the app settings needed by the demo, deploys the package, and fails the run if `/health` does not become healthy. It leaves the existing App Service plan unchanged. The separate `infra/main.bicep` template creates a **Basic B1** plan; do not run it if you intend to keep an existing F1 plan.

## Cost and data notes

The pipeline does not provision or resize the App Service plan. Check the App Service plan's pricing and limitations in the Azure portal. The optional Bicep template uses a **Basic B1** Linux App Service plan, which is billable while provisioned.

The demo stores SQLite data under `/home/data`, which is persistent App Service storage for this single-instance demo. SQLite on local App Service storage is not intended for multi-instance scale-out or production business data; use Azure SQL or another managed database for that scenario. Do not put real customer information in this demo.

The app demonstrates an engineering workspace with a support queue, a development backlog, and reporting pages backed by fictional data. Support ticket follow-up notes are role-protected. On upgrade, the database migration archives the previous booking and incident tables as `LegacyBookings` and `LegacyIncidents`; those tables are not used by the demo.

The pipeline disables email-confirmation requirements because the demo uses a no-op email sender. This permits self-registration, but new accounts receive only the `SupportAgent` role; do not use this public registration configuration for a production deployment. There is no demo Supervisor account provisioned by this pipeline.

The pipeline uses xUnit via `dotnet test`; failed tests block deployment and TRX results are published to the Azure DevOps run.
