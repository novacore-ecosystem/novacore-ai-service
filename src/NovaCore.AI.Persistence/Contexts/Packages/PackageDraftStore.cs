using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Persistence.Contexts.Packages;

public sealed class PackageDraftStore(AiDbContext context) : IPackageDraftStore
{
    public async Task<ContextPackageDraft?> FindAsync(
        Guid id,
        CancellationToken ct = default)
        => await context.ContextPackageDrafts.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<ContextPackageDraft[]> ListAsync(CancellationToken ct = default)
        => await context.ContextPackageDrafts
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToArrayAsync(ct);

    public void Add(ContextPackageDraft draft)
        => context.ContextPackageDrafts.Add(draft);

    public void Remove(ContextPackageDraft draft)
        => context.ContextPackageDrafts.Remove(draft);

    public async Task SaveAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}
