using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Commands.CreateConfiguration;

public sealed class CreateConfigurationHandler(
    IContextConfigStore store,
    ContextConfigurationLookup lookup,
    ContextAuditor auditor) : ICommandHandler<CreateConfigurationCommand, ContextConfiguration>
{
    public async Task<ContextConfiguration> Handle(
        CreateConfigurationCommand request,
        CancellationToken ct = default)
    {
        await lookup.EnsureNameFreeAsync(
            request.Name,
            null,
            ct);
        await lookup.EnsureTargetsExistAsync(request.Selectors, ct);
        var configuration = ContextConfiguration.Create(
            request.Name,
            request.Description,
            request.Selectors);
        store.Add(configuration);
        auditor.Record(
            "configuration.created",
            "configuration",
            configuration.Id,
            configuration.Name);
        await store.SaveAsync(ct);

        return configuration;
    }
}
