using Amazon.S3;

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

    public static AmazonS3Client S3()
        => new(
            "minioadmin",
            "minioadmin-local",
            new AmazonS3Config
            {
                ServiceURL = Environment.GetEnvironmentVariable("AI_TEST_MINIO") ?? "http://localhost:9000",
                ForcePathStyle = true,
            });
}
