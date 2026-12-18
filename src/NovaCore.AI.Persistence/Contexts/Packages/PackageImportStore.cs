using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Persistence.Contexts.Packages;

public sealed class PackageImportStore(AiDbContext context) : IPackageImportStore
{
    public async Task<ContextPackageImport?> FindAsync(
        Guid packageId,
        string version,
        CancellationToken ct = default)
        => await context.ContextPackageImports
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.PackageId == packageId && x.Version == version, ct);

    public async Task<ContextPackageImport[]> ListAsync(CancellationToken ct = default)
        => await context.ContextPackageImports
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToArrayAsync(ct);

    public void Add(ContextPackageImport import)
        => context.ContextPackageImports.Add(import);
}
