using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Abstractions.Packages;

/// <summary>
/// Import records of the tenant; saved through the context store
/// </summary>
public interface IPackageImportStore
{
    Task<ContextPackageImport?> FindAsync(
        Guid packageId,
        string version,
        CancellationToken ct = default);

    Task<ContextPackageImport[]> ListAsync(CancellationToken ct = default);

    void Add(ContextPackageImport import);
}
