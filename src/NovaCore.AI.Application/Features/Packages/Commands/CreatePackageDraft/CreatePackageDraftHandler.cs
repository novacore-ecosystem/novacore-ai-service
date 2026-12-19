using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Packages.Common;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Commands.CreatePackageDraft;

public sealed class CreatePackageDraftHandler(
    IPackageDraftStore drafts,
    PackageDraftLookup lookup,
    ContextAuditor auditor) : ICommandHandler<CreatePackageDraftCommand, ContextPackageDraft>
{
    public async Task<ContextPackageDraft> Handle(
        CreatePackageDraftCommand request,
        CancellationToken ct = default)
    {
        var input = request.Input;
        await lookup.EnsureFilesUsableAsync(input.FileIds, ct);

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
}
