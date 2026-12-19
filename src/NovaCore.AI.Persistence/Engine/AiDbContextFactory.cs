using Microsoft.EntityFrameworkCore.Design;

namespace NovaCore.AI.Persistence.Engine;

/// <summary>
/// Builds the context for EF design-time tools
/// </summary>
public sealed class AiDbContextFactory : IDesignTimeDbContextFactory<AiDbContext>
{
    /// <summary>
    /// Creates a context without the application host
    /// </summary>
    /// <param name="args">Tool arguments</param>
    /// <returns>The context</returns>
    public AiDbContext CreateDbContext(string[] args)
    {
        // Scaffolding never connects, so a placeholder is enough when the variable is unset
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Host=localhost;Database=ai";

        var options = new DbContextOptionsBuilder<AiDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AiDbContext(options);
    }
}
