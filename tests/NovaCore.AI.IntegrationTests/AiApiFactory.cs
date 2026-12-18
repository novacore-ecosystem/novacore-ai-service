using Amazon.S3;
using Amazon.S3.Util;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using MongoDB.Driver;

using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.Domain.Models.Documents;
using NovaCore.AI.Domain.Models.Enums;
using NovaCore.AI.Persistence.Engine;
using NovaCore.AI.Persistence.Mongo;

using Npgsql;

namespace NovaCore.AI.IntegrationTests;

/// <summary>
/// Hosts the API against the local PostgreSQL, MongoDB and MinIO, with a database and bucket of its own
/// </summary>
public class AiApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    /// <summary>Database this factory uses in both PostgreSQL and MongoDB</summary>
    public string Database { get; } = $"ai_it_{Guid.NewGuid():N}";
    /// <summary>Bucket this factory uses</summary>
    public string Bucket => Database.Replace('_', '-');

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
    /// Creates the database and bucket, applies the schema and seeds a mock model and the platform defaults
    /// </summary>
    public async Task InitializeAsync()
    {
        await CreateDatabaseAsync();
        await using var scope = Services.CreateAsyncScope();
        await scope.ServiceProvider
            .GetRequiredService<AiDbContext>()
            .Database
            .MigrateAsync();

        using var s3 = LocalInfra.S3();
        await s3.PutBucketAsync(Bucket);
        await scope.ServiceProvider
            .GetRequiredService<HostMongoInitializer>()
            .EnsureIndexesAsync();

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

    /// <summary>
    /// Adds settings on top of the common ones
    /// </summary>
    /// <param name="builder">Host builder</param>
    protected virtual void ConfigureSettings(IWebHostBuilder builder)
    {
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection", LocalInfra.Postgres(Database));
        builder.UseSetting("ConnectionStrings:MongoDB", LocalInfra.Mongo);
        builder.UseSetting("Mongo:Database", Database);
        builder.UseSetting("Ai:Platform:MockProviderEnabled", "true");
        builder.UseSetting("Storage:Bucket", Bucket);
        builder.UseSetting("Jobs:Enabled", "false");
        ConfigureSettings(builder);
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

        using var s3 = LocalInfra.S3();
        AmazonS3Util.DeleteS3BucketWithObjectsAsync(s3, Bucket).GetAwaiter().GetResult();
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
