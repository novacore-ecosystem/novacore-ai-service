using NovaCore.AI.Domain.Composition;
using NovaCore.AI.Domain.Context;
using NovaCore.AI.Domain.Packages;
using NovaCore.BuildingBlock.Persistence.Ef.DbContext;

namespace NovaCore.AI.Persistence.Engine;

public sealed class AiDbContext(DbContextOptions<AiDbContext> options)
    : DbContextBase(options)
{
    public DbSet<TenantModelSettings> TenantModelSettings { get; set; } = null!;
    public DbSet<FunctionModelOverride> FunctionModelOverrides { get; set; } = null!;
    public DbSet<ProviderCredential> ProviderCredentials { get; set; } = null!;
    public DbSet<ContextFolder> ContextFolders { get; set; } = null!;
    public DbSet<ContextFile> ContextFiles { get; set; } = null!;
    public DbSet<ContextFileVersion> ContextFileVersions { get; set; } = null!;
    public DbSet<ContextAuditEntry> ContextAuditEntries { get; set; } = null!;
    public DbSet<ContextConfiguration> ContextConfigurations { get; set; } = null!;
    public DbSet<ContextAssignment> ContextAssignments { get; set; } = null!;
    public DbSet<ContextPackageDraft> ContextPackageDrafts { get; set; } = null!;
    public DbSet<ContextPackageImport> ContextPackageImports { get; set; } = null!;
}
