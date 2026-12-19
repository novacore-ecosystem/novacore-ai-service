using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Features.Composition.Common;

public sealed class ContextConfigurationLookup(
    IContextConfigStore store,
    IContextStore contextStore)
{
    public async Task<ContextConfiguration> GetAsync(
        Guid id,
        CancellationToken ct = default)
        => await store.FindConfigurationAsync(id, ct)
            ?? throw new NotFoundException(nameof(ContextConfiguration), id);

    public async Task EnsureTargetsExistAsync(
        IEnumerable<ContextSelector> selectors,
        CancellationToken ct = default)
    {
        foreach (var selector in selectors)
        {
            if (selector.Kind == SelectorKind.Folder)
            {
                var folder = await contextStore.FindFolderAsync(selector.TargetId ?? Guid.Empty, ct);
                if (folder is null || folder.Status != ResourceStatus.Active)
                    throw new BadRequestException($"Folder {selector.TargetId} does not exist.");
            }

            if (selector.Kind == SelectorKind.File)
            {
                var file = await contextStore.FindFileAsync(selector.TargetId ?? Guid.Empty, ct);
                if (file is null || file.Status != ResourceStatus.Active)
                    throw new BadRequestException($"File {selector.TargetId} does not exist.");
            }
        }
    }

    public async Task EnsureNameFreeAsync(
        string name,
        Guid? exceptId,
        CancellationToken ct = default)
    {
        var taken = await store.ConfigurationNameTakenAsync(name.Trim(), exceptId, ct);
        if (taken)
            throw new ConflictException($"A configuration named '{name.Trim()}' already exists.");
    }
}
