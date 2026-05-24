using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;


namespace ManagedIdentityToGraph;

public class LoadUsersFromGraphWithClient
{
    private readonly ILogger<LoadUsersFromGraphWithClient> _logger;
    // Safe the GraphServiceClient as a private readonly field to be used in the function
    private readonly GraphServiceClient _graphServiceClient;

    // Inject the GraphServiceClient through the constructor
    public LoadUsersFromGraphWithClient(ILogger<LoadUsersFromGraphWithClient> logger, GraphServiceClient graphServiceClient)
    {
        _logger = logger;
        _graphServiceClient = graphServiceClient;
    }

    // Change the function to be asynchronous to allow for async calls to Microsoft Graph
    [Function("LoadUsersFromGraphWithClient")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req,
        FunctionContext executionContext
        )
    {
        _logger.LogInformation("Loading graph users using GraphServiceClient");

        // Request users from the GraphServiceClient directly, it is all managed by dependency injection and the Microsoft Graph SDK, so we don't have to worry about tokens or HTTP requests
        var users = await _graphServiceClient.Users
            .GetAsync((req) =>
            {
                    req.QueryParameters.Select = [ "id","displayName"];
                    req.QueryParameters.Top = 3;
            }, executionContext.CancellationToken);


        // You do however need to do a select on the result, or you will get very large objects
        return new JsonResult(users!.Value?.Select(x => new {x.Id, x.DisplayName}));
    }

}