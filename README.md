# ManagedIdentityToGraph

This is a demo project that shows how you can use a managed identity to call the Microsoft Graph API from your Azure Function.

## LoadUsersFromGraph

Endpoint: `/api/LoadUsersFromGraph`

1. Get TokenCredential from dependency injection.
1. Use the TokenCredential to get an access token for the Microsoft Graph API.
1. Use the access token to call the Microsoft Graph API and get a list of users.
1. Return the list of users as a JSON response.