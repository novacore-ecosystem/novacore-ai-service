using NovaCore.AI.Domain.Context.Enums;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Packages;

public sealed class PackageDraftService(
    IPackageDraftStore drafts,
    IContextStore context,
    ContextAuditor auditor)
{
    public Task<ContextPackageDraft[]> ListAsync(CancellationToken ct = default)
        => drafts.ListAsync(ct);

    public async Task<ContextPackageDraft> GetAsync(
        Guid id,
        CancellationToken ct = default)
        => await drafts.FindAsync(id, ct)
            ?? throw new NotFoundException(nameof(ContextPackageDraft), id);

    public async Task<ContextPackageDraft> CreateAsync(
        PackageDraftInput input,
        CancellationToken ct = default)
    {
        await EnsureFilesUsableAsync(input.FileIds, ct);

        var draft = ContextPackageDraft.Create(
            input.Name,
            input.Description,
            input.Category,
            input.Tags,
            input.CoverUrl,
            input.PublisherName,
            input.FileIds);
        drafts.Add(draft);
        auditor.Record(
            "package.draft-created",
            "package-draft",
            draft.Id);
        await drafts.SaveAsync(ct);

        return draft;
    }

    public async Task<ContextPackageDraft> UpdateAsync(
        Guid id,
        PackageDraftInput input,
        CancellationToken ct = default)
    {
        var draft = await GetAsync(id, ct);
        await EnsureFilesUsableAsync(input.FileIds, ct);

        draft.Change(
            input.Name,
            input.Description,
            input.Category,
            input.Tags,
            input.CoverUrl,
            input.PublisherName,
            input.FileIds);
        auditor.Record(
            "package.draft-updated",
            "package-draft",
            draft.Id);
        await drafts.SaveAsync(ct);

        return draft;
    }

    public async Task DeleteAsync(
        Guid id,
        CancellationToken ct = default)
    {
        var draft = await GetAsync(id, ct);
        drafts.Remove(draft);
        auditor.Record(
            "package.draft-deleted",
            "package-draft",
            draft.Id);
        await drafts.SaveAsync(ct);
    }

    private async Task EnsureFilesUsableAsync(
        IReadOnlyCollection<Guid> fileIds,
        CancellationToken ct)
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
