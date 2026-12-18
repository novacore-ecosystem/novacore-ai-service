namespace NovaCore.AI.IntegrationTests;

/// <summary>
/// Connection settings of the local containers started by the compose file
/// </summary>
public static class LocalInfra
{
    public static string Postgres(string database)
        => Environment.GetEnvironmentVariable("AI_TEST_POSTGRES")
            ?? $"Host=localhost;Port=5432;Database={database};Username=postgres;Password=local-dev-postgres-password";

    public static string Mongo
        => Environment.GetEnvironmentVariable("AI_TEST_MONGO")
            ?? "mongodb://localhost:27017";
}
