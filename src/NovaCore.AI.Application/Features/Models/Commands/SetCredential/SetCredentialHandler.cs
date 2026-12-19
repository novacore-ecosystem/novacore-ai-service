using NovaCore.AI.Application.Common.Models;

namespace NovaCore.AI.Application.Features.Models.Commands.SetCredential;

public sealed class SetCredentialHandler(
    ITenantModelConfigStore store,
    ISecretProtector protector,
    ModelConfigCache configCache) : ICommandHandler<SetCredentialCommand, ProviderCredential>
{
    public async Task<ProviderCredential> Handle(
        SetCredentialCommand request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Secret))
            throw new BadRequestException("Secret is required.");

        var key = request.Provider.Trim().ToLowerInvariant();
        var secret = request.Secret.Trim();
        var cipher = protector.Protect(secret);
        var hint = secret[^Math.Min(4, secret.Length)..];
        var existing = await store.FindCredentialAsync(key, ct);
        var credential = existing ?? ProviderCredential.Create(
            key,
            cipher,
            hint,
            request.BaseUrl);
        if (existing is not null)
            credential.Replace(
                cipher,
                hint,
                request.BaseUrl);

        await store.SaveCredentialAsync(credential, ct);
        await configCache.InvalidateTenantAsync(ct);

        return credential;
    }
}
