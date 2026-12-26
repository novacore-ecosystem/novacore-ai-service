using NovaCore.AI.API;
using NovaCore.AI.Application;
using NovaCore.AI.Infrastructure;
using NovaCore.AI.Infrastructure.Tenancy;
using NovaCore.AI.Persistence;
using NovaCore.BuildingBlock.Observability.Logging;
using NovaCore.BuildingBlock.Observability.Logging.Configuration;
using NovaCore.BuildingBlock.Observability.Logging.Seq;
using NovaCore.BuildingBlock.Observability.Logging.Seq.Configuration;
using NovaCore.BuildingBlock.Observability.Tracing;
using NovaCore.BuildingBlock.Observability.Tracing.Configuration;
using NovaCore.BuildingBlock.Vault;
using NovaCore.BuildingBlock.Vault.Configuration;
using NovaCore.BuildingBlock.Web.RequestLogging;
using NovaCore.BuildingBlock.Web.RequestLogging.Configuration;

using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Personal secret files are added after environment variables and the command line, so they always win; only Vault is read later
builder.Configuration
    .AddJsonFile(
        "appsettings.secret.json",
        optional: true,
        reloadOnChange: false)
    .AddJsonFile(
        $"appsettings.{builder.Environment.EnvironmentName}.secret.json",
        optional: true,
        reloadOnChange: false);

var vault = builder.Configuration
    .GetSection("Vault")
    .Get<VaultOptions>() ?? new();
await builder.Configuration.AddVaultSecretsAsync(vault);

builder.Host.UseSerilog((context, config) => config
    .ConfigureAppLogging(
        "ai-api",
        context.Configuration
            .GetSection("Logging:App")
            .Get<AppLoggingOptions>())
    .WriteToSeq(
        context.Configuration
            .GetSection("Logging:Seq")
            .Get<SeqLoggingOptions>() ?? new()
            {
                Enabled = false,
            }));

// Tenancy comes first: the database context follows the current tenant
builder.Services
    .AddTenancy(builder.Configuration)
    .AddPersistence(builder.Configuration)
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation(builder.Configuration)
    .AddOtlpTracing(
        "ai-api",
        builder.Configuration
            .GetSection("Tracing")
            .Get<TracingOptions>() ?? new()
            {
                Enabled = false,
            },
        tracing => tracing
            .AddPersistenceTracing());

var app = builder.Build();

// Request log
app.UseAppRequestLogging(
    builder.Configuration
        .GetSection("RequestLogging")
        .Get<RequestLoggingOptions>());

// Migrations and seeding run separately, before this service starts
app.UseApplication();

app.Run();

/// <summary>
/// Entry point marker for integration tests
/// </summary>
public partial class Program
{
}
