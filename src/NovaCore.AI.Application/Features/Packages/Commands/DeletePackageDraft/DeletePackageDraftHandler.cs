using NovaCore.AI.Application.Abstractions.Packages;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Packages.Common;
using NovaCore.AI.Application.Features.Packages.DTOs;
using NovaCore.AI.Domain.Packages;

namespace NovaCore.AI.Application.Features.Packages.Commands.DeletePackageDraft;

public sealed class DeletePackageDraftHandler(
    IPackageDraftStore drafts,
    PackageDraftLookup lookup,
    ContextAuditor auditor) : ICommandHandler<DeletePackageDraftCommand>
{
    public async Task Handle(
        DeletePackageDraftCommand request,
        CancellationToken ct = default)
    {
        var draft = await lookup.GetAsync(request.Id, ct);
        drafts.Remove(draft);
        auditor.Record(
            "package.draft-deleted",
            "package-draft",
            draft.Id);
        await drafts.SaveAsync(ct);
    }
}
