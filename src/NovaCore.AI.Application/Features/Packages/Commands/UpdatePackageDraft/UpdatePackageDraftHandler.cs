using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Packages.Common;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Commands.UpdatePackageDraft;

public sealed class UpdatePackageDraftHandler(
    IPackageDraftStore drafts,
    PackageDraftLookup lookup,
    ContextAuditor auditor) : ICommandHandler<UpdatePackageDraftCommand, ContextPackageDraft>
{
    public async Task<ContextPackageDraft> Handle(
        UpdatePackageDraftCommand request,
        CancellationToken ct = default)
    {
        var input = request.Input;
        var draft = await lookup.GetAsync(request.Id, ct);
        await lookup.EnsureFilesUsableAsync(input.FileIds, ct);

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
}
