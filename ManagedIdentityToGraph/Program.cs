using Azure.Core;
using Azure.Identity;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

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

builder.Build().Run();
