using Microsoft.Extensions.DependencyInjection;
using Microsoft.Graph;

namespace ManagedIdentityToGraph.GraphExtensions;

internal static class GraphServiceExtensions
{

    /// <summary>
    /// This extension method registers the GraphServiceClient using the factory pattern with dependency injection. It first registers the Kiota handlers, then it registers an HttpClient that will be used by the GraphServiceClient to make requests to Microsoft Graph. Finally, it registers the GraphServiceClient itself, which is created using the GraphClientFactory. This allows for better performance and resource management by reusing the HttpClient instance and properly managing the lifecycle of the GraphServiceClient.
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    internal static IServiceCollection AddGraphServiceClient(this IServiceCollection services)
    {
        // Register kiota handlers
        services.AddKiotaHandlers();

        // Register HttpClient for GraphClientFactory and attach Kiota handlers to it. The HttpClient will be used by the GraphServiceClient to make requests to Microsoft Graph.
        // See https://learn.microsoft.com/en-us/openapi/kiota/tutorials/dotnet-dependency-injection for more information. This is the most efficient way to use the GraphServiceClient with dependency injection, as it allows for better performance and resource management by reusing the HttpClient instance.
        services.AddHttpClient<GraphClientFactory>((sp, client) =>
        {

        }).AttachKiotaHandlers();

        // Register the GraphClientFacotry to create instances of the GraphServiceClient. The factory is registered by the AddHttpClient method, so we can resolve it from the service provider to create the GraphServiceClient.
        services.AddTransient<GraphServiceClient>(serviceProvider => serviceProvider.GetRequiredService<GraphClientFactory>().CreateGraphServiceClient());

        return services;
    }
}
