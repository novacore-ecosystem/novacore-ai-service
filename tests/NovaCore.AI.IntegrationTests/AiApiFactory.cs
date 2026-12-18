using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

using MongoDB.Driver;

using Npgsql;

namespace NovaCore.AI.IntegrationTests;

/// <summary>
/// Hosts the API against the local PostgreSQL and MongoDB, with databases of its own
/// </summary>
public sealed class AiApiFactory : WebApplicationFactory<Program>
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

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection", LocalInfra.Postgres(Database));
        builder.UseSetting("ConnectionStrings:MongoDB", LocalInfra.Mongo);
        builder.UseSetting("Mongo:Database", Database);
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
}
