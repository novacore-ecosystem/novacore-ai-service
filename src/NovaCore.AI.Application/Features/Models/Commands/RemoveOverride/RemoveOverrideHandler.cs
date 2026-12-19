using NovaCore.AI.Application.Common.Models;

namespace NovaCore.AI.Application.Features.Models.Commands.RemoveOverride;

public sealed class RemoveOverrideHandler(
    ITenantModelConfigStore store,
    ModelConfigCache configCache) : ICommandHandler<RemoveOverrideCommand>
{
    public async Task Handle(
        RemoveOverrideCommand request,
        CancellationToken ct = default)
    {
        var existed = await store.DeleteOverrideAsync(request.Id, ct);
        if (!existed)
            throw new NotFoundException(nameof(FunctionModelOverride), request.Id);

        await configCache.InvalidateTenantAsync(ct);
    }
}
