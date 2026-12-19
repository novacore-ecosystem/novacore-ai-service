using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Commands.RemoveAssignment;

public sealed class RemoveAssignmentHandler(
    IContextConfigStore store,
    ContextAuditor auditor) : ICommandHandler<RemoveAssignmentCommand>
{
    public async Task Handle(
        RemoveAssignmentCommand request,
        CancellationToken ct = default)
    {
        var assignment = await store.FindAssignmentByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(ContextAssignment), request.Id);
        store.Remove(assignment);
        auditor.Record(
            "assignment.removed",
            "assignment",
            request.Id,
            $"{assignment.Application}/{assignment.Feature}");
        await store.SaveAsync(ct);
    }
}
