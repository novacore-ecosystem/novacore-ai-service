using NovaCore.AI.Application.Abstractions.Composition;
using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Application.Features.Composition.Common;

namespace NovaCore.AI.Application.Features.Composition.Commands.ReplaceConfiguration;

public sealed class ReplaceConfigurationHandler(
    IContextConfigStore store,
    ContextConfigurationLookup lookup,
    ContextAuditor auditor) : ICommandHandler<ReplaceConfigurationCommand, ContextConfiguration>
{
    public async Task<ContextConfiguration> Handle(
        ReplaceConfigurationCommand request,
        CancellationToken ct = default)
    {
        var configuration = await lookup.GetAsync(request.Id, ct);
        await lookup.EnsureNameFreeAsync(
            request.Name,
            request.Id,
            ct);
        await lookup.EnsureTargetsExistAsync(request.Selectors, ct);
        configuration.Replace(
            request.Name,
            request.Description,
            request.Selectors);
        auditor.Record(
            "configuration.changed",
            "configuration",
            request.Id,
            $"v{configuration.Version}");
        await store.SaveAsync(ct);

        return configuration;
    }
}
