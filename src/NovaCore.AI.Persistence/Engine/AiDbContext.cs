using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.AI.Persistence.Engine;

public sealed class AiDbContext(DbContextOptions<AiDbContext> options)
    : DbContextBase(options)
{
    public DbSet<TenantModelSettings> TenantModelSettings { get; set; } = null!;
    public DbSet<FunctionModelOverride> FunctionModelOverrides { get; set; } = null!;
    public DbSet<ProviderCredential> ProviderCredentials { get; set; } = null!;
}
