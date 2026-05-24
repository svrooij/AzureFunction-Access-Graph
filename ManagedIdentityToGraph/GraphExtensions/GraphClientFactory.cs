using Azure.Core;
using Microsoft.Graph;

namespace ManagedIdentityToGraph.GraphExtensions;

internal class GraphClientFactory
{
    private readonly TokenCredential _tokenCredential;
    private readonly HttpClient _httpClient;

    public GraphClientFactory(TokenCredential tokenCredential, HttpClient httpClient)
    {
        _tokenCredential = tokenCredential;
        _httpClient = httpClient;
    }

    public GraphServiceClient CreateGraphServiceClient()
    {
        return new GraphServiceClient(_httpClient, authenticationProvider: new Microsoft.Kiota.Authentication.Azure.AzureIdentityAuthenticationProvider(_tokenCredential, scopes: new[] { "https://graph.microsoft.com/.default" }));
    }
}
