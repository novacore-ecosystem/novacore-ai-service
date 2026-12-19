using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Domain.Context.Enums;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Common;

public sealed class PackageDraftLookup(
    IPackageDraftStore drafts,
    IContextStore context)
{
    public async Task<ContextPackageDraft> GetAsync(
        Guid id,
        CancellationToken ct = default)
        => await drafts.FindAsync(id, ct)
            ?? throw new NotFoundException(nameof(ContextPackageDraft), id);

    public async Task EnsureFilesUsableAsync(
        IReadOnlyCollection<Guid> fileIds,
        CancellationToken ct = default)
    {
        var ids = fileIds.Distinct().ToArray();
        var files = await context.FindFilesAsync(ids, ct);
        var usable = files
            .Where(x => x.Status == ResourceStatus.Active && x.CurrentVersion > 0)
            .Select(x => x.Id)
            .ToHashSet();
        var missing = ids.Where(x => !usable.Contains(x)).ToArray();
        if (missing.Length > 0)
            throw new BadRequestException($"Files not found or without content: {string.Join(", ", missing)}.");
    }
}
