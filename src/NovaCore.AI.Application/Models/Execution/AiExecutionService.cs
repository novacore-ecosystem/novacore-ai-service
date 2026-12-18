namespace NovaCore.AI.Application.Models.Execution;

public sealed class AiExecutionService(
    IModelResolver resolver,
    IEnumerable<IAiProvider> providers,
    IPlatformCredentials platformCredentials,
    ITenantModelConfigStore tenantStore,
    ISecretProtector protector) : IAiExecutionService
{
    public async Task<AiChatResult> ChatAsync(
        AiChatRequest request,
        CancellationToken ct = default)
    {
        if (request.Messages.Count == 0)
            throw new BadRequestException("At least one message is required.");

        var modelRequest = new ModelRequest(
            request.Application,
            request.Feature,
            request.Required,
            request.Tier);
        var resolved = await resolver.ResolveAsync(modelRequest, ct);

        var provider = providers.FirstOrDefault(x => x.Key == resolved.Provider)
            ?? throw new BadRequestException($"Provider '{resolved.Provider}' has no integration.");
        var access = await FindAccessAsync(resolved, ct);

        var providerRequest = new AiProviderRequest(
            resolved.Model,
            request.Messages,
            request.MaxOutputTokens,
            request.Temperature);
        var response = await provider.ChatAsync(
            providerRequest,
            access,
            ct);

        return new AiChatResult(
            response.Content,
            response.InputTokens,
            response.OutputTokens,
            resolved);
    }

    private async Task<ProviderAccess> FindAccessAsync(
        ResolvedModel resolved,
        CancellationToken ct)
    {
        if (resolved.CredentialSource == CredentialSource.Platform)
            return platformCredentials.Find(resolved.Provider)
                ?? throw new BadRequestException($"No platform credential for '{resolved.Provider}'.");

        var credential = await tenantStore.FindCredentialAsync(resolved.Provider, ct);
        if (credential is null || !credential.IsActive)
            throw new BadRequestException($"No tenant credential for '{resolved.Provider}'.");

        return new ProviderAccess(
            protector.Unprotect(credential.EncryptedSecret),
            credential.BaseUrl);
    }
}
