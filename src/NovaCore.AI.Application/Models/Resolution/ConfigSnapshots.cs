namespace NovaCore.AI.Application.Models.Resolution;

public sealed record ModelInfo(
    string Id,
    string Provider,
    string Model,
    ModelTier Tier,
    ModelCapabilities Capabilities,
    bool Enabled);

public sealed record PlatformSnapshot(
    string DefaultModelId,
    Dictionary<string, string> TierModels,
    Dictionary<string, ModelInfo> Models)
{
    /// <summary>
    /// Picks the model id for a tier
    /// </summary>
    /// <param name="tier">Wanted tier</param>
    /// <returns>Catalog id of the tier model, or the default</returns>
    public string ModelFor(ModelTier? tier)
        => tier is not null && TierModels.TryGetValue(tier.Value.ToString(), out var id)
            ? id
            : DefaultModelId;
}

public sealed record FunctionChoice(
    string Application,
    string Feature,
    string? Provider,
    string? Model,
    CredentialSource CredentialSource,
    ModelTier? Tier);

public sealed record TenantDefaults(
    string? Provider,
    string? Model,
    CredentialSource CredentialSource,
    ModelTier? Tier);

public sealed record TenantSnapshot(
    TenantDefaults? Defaults,
    List<FunctionChoice> Overrides,
    List<string> CredentialProviders);
