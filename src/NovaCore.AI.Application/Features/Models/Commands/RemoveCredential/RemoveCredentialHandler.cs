using NovaCore.AI.Application.Common.Models;

namespace NovaCore.AI.Application.Features.Models.Commands.RemoveCredential;

public sealed class RemoveCredentialHandler(
    ITenantModelConfigStore store,
    ModelConfigCache configCache) : ICommandHandler<RemoveCredentialCommand>
{
    public async Task Handle(
        RemoveCredentialCommand request,
        CancellationToken ct = default)
    {
        var key = request.Provider.Trim().ToLowerInvariant();
        var existed = await store.DeleteCredentialAsync(key, ct);
        if (!existed)
            throw new NotFoundException(nameof(ProviderCredential), request.Provider);

        await configCache.InvalidateTenantAsync(ct);
    }
}
