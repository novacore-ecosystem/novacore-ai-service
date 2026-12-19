using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Commands.DeleteConfiguration;

public sealed class DeleteConfigurationHandler(
    IContextConfigStore store,
    ContextConfigurationLookup lookup,
    ContextAuditor auditor) : ICommandHandler<DeleteConfigurationCommand>
{
    public async Task Handle(
        DeleteConfigurationCommand request,
        CancellationToken ct = default)
    {
        var configuration = await lookup.GetAsync(request.Id, ct);
        var inUse = await store.ConfigurationInUseAsync(request.Id, ct);
        if (inUse)
            throw new ConflictException("The configuration is assigned; remove its assignments first.");

        store.Remove(configuration);
        auditor.Record(
            "configuration.deleted",
            "configuration",
            request.Id,
            configuration.Name);
        await store.SaveAsync(ct);
    }
}
