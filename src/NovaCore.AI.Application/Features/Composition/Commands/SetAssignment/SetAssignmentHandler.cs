using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Commands.SetAssignment;

public sealed class SetAssignmentHandler(
    IContextConfigStore store,
    ContextConfigurationLookup lookup,
    ContextAuditor auditor) : ICommandHandler<SetAssignmentCommand, ContextAssignment>
{
    public async Task<ContextAssignment> Handle(
        SetAssignmentCommand request,
        CancellationToken ct = default)
    {
        await lookup.GetAsync(request.ConfigurationId, ct);
        var app = request.Application.Trim().ToLowerInvariant();
        var feat = request.Feature.Trim().ToLowerInvariant();
        var existing = await store.FindAssignmentAsync(app, feat, ct);
        var assignment = existing ?? ContextAssignment.Create(
            request.Application,
            request.Feature,
            request.ConfigurationId,
            request.MaxTokens);
        if (existing is not null)
            assignment.Change(
                request.ConfigurationId,
                request.MaxTokens,
                request.IsActive);
        else
        {
            store.Add(assignment);
            if (!request.IsActive)
                assignment.Change(
                    request.ConfigurationId,
                    request.MaxTokens,
                    false);
        }

        auditor.Record(
            "assignment.set",
            "assignment",
            assignment.Id,
            $"{app}/{feat}");
        await store.SaveAsync(ct);

        return assignment;
    }
}
