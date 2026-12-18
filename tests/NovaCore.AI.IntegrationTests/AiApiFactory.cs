using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.Domain.Models.Documents;
using NovaCore.AI.Domain.Models.Enums;
using NovaCore.AI.Persistence.Engine;

using Npgsql;

namespace NovaCore.AI.IntegrationTests;

/// <summary>
/// Hosts the API against the local PostgreSQL and MongoDB, with databases of its own
/// </summary>
public sealed class AiApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    /// <summary>Database this factory uses in both PostgreSQL and MongoDB</summary>
    public string Database { get; } = $"ai_it_{Guid.NewGuid():N}";

    /// <summary>
    /// Creates the PostgreSQL database; call before the first request
    /// </summary>
    public async Task CreateDatabaseAsync()
    {
        await using var connection = new NpgsqlConnection(LocalInfra.Postgres("postgres"));
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE \"{Database}\"";
        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Creates the database, applies the schema and seeds a mock model and the platform defaults
    /// </summary>
    public async Task InitializeAsync()
    {
        await CreateDatabaseAsync();
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider
            .GetRequiredService<AiDbContext>()
            .Database
            .MigrateAsync();

        var catalog = scope.ServiceProvider.GetRequiredService<IModelCatalogStore>();
        await catalog.UpsertAsync(Mock("mock-small", ModelTier.Economy));
        await catalog.UpsertAsync(Mock("mock-large", ModelTier.Premium));
        await scope.ServiceProvider
            .GetRequiredService<IPlatformSettingsStore>()
            .SaveAsync(new PlatformModelSettings
            {
                Id = PlatformModelSettings.SingletonId,
                DefaultModelId = "mock/mock-small",
                TierModels = new()
                {
                    ["Economy"] = "mock/mock-small",
                    ["Premium"] = "mock/mock-large",
                },
            });
    }

    Task IAsyncLifetime.DisposeAsync() => Task.CompletedTask;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection", LocalInfra.Postgres(Database));
        builder.UseSetting("ConnectionStrings:MongoDB", LocalInfra.Mongo);
        builder.UseSetting("Mongo:Database", Database);
        builder.UseSetting("Ai:Platform:MockProviderEnabled", "true");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;

        NpgsqlConnection.ClearAllPools();
        using var connection = new NpgsqlConnection(LocalInfra.Postgres("postgres"));
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"DROP DATABASE IF EXISTS \"{Database}\" WITH (FORCE)";
        command.ExecuteNonQuery();

        new MongoClient(LocalInfra.Mongo).DropDatabase(Database);
    }

    private static ModelDefinition Mock(string model, ModelTier tier)
        => new()
        {
            Id = ModelDefinition.BuildId("mock", model),
            Provider = "mock",
            Model = model,
            DisplayName = model,
            Tier = tier,
            Capabilities = ModelCapabilities.Chat | ModelCapabilities.JsonOutput,
            ContextWindow = 8000,
            MaxOutputTokens = 1000,
            Enabled = true,
        };
}
