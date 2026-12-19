using NovaCore.AI.Application.Features.Execution.DTOs;
using NovaCore.AI.Application.Common.Models;

namespace NovaCore.AI.Application.Features.Execution.Commands.Chat;

public sealed class ChatHandler(
    IModelResolver resolver,
    IEnumerable<IAiProvider> providers,
    IPlatformCredentials platformCredentials,
    ITenantModelConfigStore tenantStore,
    ISecretProtector protector,
    IContextComposer composer) : ICommandHandler<ChatCommand, ChatResult>
{
    public async Task<ChatResult> Handle(
        ChatCommand request,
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

        var (messages, usage) = await WithContextAsync(
            request,
            ct);
        var providerRequest = new AiProviderRequest(
            resolved.Model,
            messages,
            request.MaxOutputTokens,
            request.Temperature);
        var response = await provider.ChatAsync(
            providerRequest,
            access,
            ct);

        return new ChatResult(
            response.Content,
            response.InputTokens,
            response.OutputTokens,
            resolved,
            usage);
    }

    private async Task<(IReadOnlyList<AiMessage>, ContextUsage?)> WithContextAsync(
        ChatCommand request,
        CancellationToken ct)
    {
        if (!request.UseContext)
            return (request.Messages, null);

        var composed = await composer.ComposeAsync(
            request.Application,
            request.Feature,
            null,
            ct);
        if (composed is null || composed.Text.Length == 0)
            return (request.Messages, null);

        var system = new AiMessage("system", $"Use this knowledge when answering:\n\n{composed.Text}");
        var usage = new ContextUsage(
            composed.TotalTokens,
            composed.Truncated,
            composed.FromCache,
            composed.Segments.Count(x => x.Included));

        return ([system, .. request.Messages], usage);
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
