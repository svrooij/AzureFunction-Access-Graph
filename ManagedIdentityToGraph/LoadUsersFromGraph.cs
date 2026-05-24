using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
// Use the System.Net.Http.Json namespace to easily read JSON responses from Microsoft Graph into C# objects
using System.Net.Http.Json;

namespace ManagedIdentityToGraph;

public class LoadUsersFromGraph
{
    private readonly ILogger<LoadUsersFromGraph> _logger;
    // Safe the TokenCredential as a private readonly field to be used in the function
    private readonly TokenCredential _tokenCredential;
    private readonly HttpClient _httpClient;

    // Inject the TokenCredential through the constructor
    public LoadUsersFromGraph(ILogger<LoadUsersFromGraph> logger, TokenCredential tokenCredential, HttpClient httpClient)
    {
        _logger = logger;
        // Assign the injected TokenCredential to the private field
        _tokenCredential = tokenCredential;
        _httpClient = httpClient;
    }

    // Change the function to be asynchronous to allow for async calls to Microsoft Graph
    [Function("LoadUsersFromGraph")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req,
        FunctionContext executionContext
        )
    {
        _logger.LogInformation("Loading graph users using token credential");

        // Get a Token for Microsoft Graph API using the injected TokenCredential. The scope is set to "https://graph.microsoft.com/.default" to request an access token for Microsoft Graph.
        var tokenResponse = await _tokenCredential.GetTokenAsync(new TokenRequestContext(new[] { "https://graph.microsoft.com/.default" }), executionContext.CancellationToken);

        var graphRequest = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/users?$select=id,displayName,mail&$top=10");
        graphRequest.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", tokenResponse.Token);

        var graphResponse = await _httpClient.SendAsync(graphRequest, executionContext.CancellationToken);
        var usersResponse = await graphResponse.Content.ReadFromJsonAsync<GraphUsersResponse>(cancellationToken: executionContext.CancellationToken);

        return new JsonResult(usersResponse!.Value);
    }

    public class GraphUser
    {
        public string? Id { get; set; }
        public string? DisplayName { get; set; }
        public string? Mail { get; set; }
    }

    public class GraphUsersResponse
    {
        public IEnumerable<GraphUser>? Value { get; set; }
    }
}