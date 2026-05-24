# ManagedIdentityToGraph

This is a demo project that shows how you can use a managed identity to call the Microsoft Graph API from your Azure Function.

## Infra

This repository has a bicep file that deploys the following resources:

- An Azure Function App with a system-assigned managed identity.
- A Service Plan for the Azure Function App.
- A Storage Account for the Azure Function App.
- A Log Analytics Workspace for the Azure Function App.
- An Application Insights instance for the Azure Function App.

Deploy the required infrastructure using the following command:

```powershell
.\scripts\CreateInfraAndSetAccess.ps1
```

```bash
az group create --name rg-managed-identity-demo --location westeurope
az deployment group create --resource-group rg-managed-identity-demo --template-file infra/main.bicep
```

### Permissions

The Azure Function App's managed identity needs to have the following permissions to call the Microsoft Graph API:

- User.Read.All

Use the guide [here](https://svrooij.io/2023/06/19/assign-additional-permissions-to-service-principal/) to assign the required permissions to the managed identity. The previous script should have given you the required object ID of the managed identity.

## Functions

### LoadUsersFromGraph

Endpoint: `/api/LoadUsersFromGraph`

1. Get TokenCredential from dependency injection.
1. Use the TokenCredential to get an access token for the Microsoft Graph API.
1. Use the access token to call the Microsoft Graph API and get a list of users.
1. Return the list of users as a JSON response.

### LoadUsersFromGraphWithClient

Endpoint: `/api/LoadUsersFromGraphWithClient`

1. Get GraphServiceClient from dependency injection.
1. Call users.GetAsync() to get a list of users from the Microsoft Graph API.
1. Return the list of users as a JSON response.

