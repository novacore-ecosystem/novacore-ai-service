using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Abstractions.Packages;

/// <summary>
/// Tenant package drafts; entities are tracked until <see cref="SaveAsync"/>
/// </summary>
public interface IPackageDraftStore
{
    Task<ContextPackageDraft?> FindAsync(
        Guid id,
        CancellationToken ct = default);

    Task<ContextPackageDraft[]> ListAsync(CancellationToken ct = default);

    void Add(ContextPackageDraft draft);
    void Remove(ContextPackageDraft draft);

    Task SaveAsync(CancellationToken ct = default);
}
