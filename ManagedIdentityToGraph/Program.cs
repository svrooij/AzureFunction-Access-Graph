using Azure.Core;
using Azure.Identity;
using ManagedIdentityToGraph.GraphExtensions;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

builder.Services.Configure<JsonSerializerOptions>(options =>
{
    options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull | JsonIgnoreCondition.WhenWritingDefault;
    options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Services.AddHttpClient();

// Configure the DefaultAzureCredential to allow authentication from any tenant and include all credential types except for those that are not relevant in a managed identity context.
builder.Services.AddSingleton<TokenCredential>((_) => new DefaultAzureCredential(new DefaultAzureCredentialOptions
{
    AdditionallyAllowedTenants = { "*" },
    ExcludeAzureCliCredential = false,
    ExcludeEnvironmentCredential = false,
    ExcludeBrokerCredential = true,
    ExcludeVisualStudioCodeCredential = true,
    ExcludeVisualStudioCredential = true,
}));

// Register the GraphServiceClient to use it instead of the HttpClient to call Microsoft Graph.
builder.Services.AddGraphServiceClient();

builder.Build().Run();
