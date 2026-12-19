namespace NovaCore.AI.Application.Features.Models.DTOs;

public sealed record ModelDto(
    string Id,
    string Provider,
    string Model,
    string DisplayName,
    ModelTier Tier,
    ModelCapabilities Capabilities,
    int ContextWindow,
    int MaxOutputTokens,
    decimal InputPricePerMillion,
    decimal OutputPricePerMillion,
    bool Enabled)
{
    public static ModelDto From(ModelDefinition x)
        => new(
            x.Id,
            x.Provider,
            x.Model,
            x.DisplayName,
            x.Tier,
            x.Capabilities,
            x.ContextWindow,
            x.MaxOutputTokens,
            x.InputPricePerMillion,
            x.OutputPricePerMillion,
            x.Enabled);
}

public sealed record PlatformDefaultsDto(
    string DefaultModelId,
    Dictionary<string, string> TierModels,
    long Version)
{
    public static PlatformDefaultsDto From(PlatformModelSettings x)
        => new(
            x.DefaultModelId,
            x.TierModels,
            x.Version);
}

public sealed record TenantDefaultsDto(
    string? Provider,
    string? Model,
    CredentialSource CredentialSource,
    ModelTier? Tier)
{
    public static TenantDefaultsDto From(TenantModelSettings x)
        => new(
            x.DefaultProvider,
            x.DefaultModel,
            x.DefaultCredentialSource,
            x.DefaultTier);
}

public sealed record FunctionOverrideDto(
    Guid Id,
    string Application,
    string Feature,
    string? Provider,
    string? Model,
    CredentialSource CredentialSource,
    ModelTier? Tier)
{
    public static FunctionOverrideDto From(FunctionModelOverride x)
        => new(
            x.Id,
            x.Application,
            x.Feature,
            x.Provider,
            x.Model,
            x.CredentialSource,
            x.Tier);
}

/// <summary>
/// A tenant credential as clients see it; the secret is never included
/// </summary>
public sealed record CredentialDto(
    string Provider,
    string Hint,
    string? BaseUrl,
    bool IsActive,
    DateTime UpdatedAt)
{
    public static CredentialDto From(ProviderCredential x)
        => new(
            x.Provider,
            x.Hint,
            x.BaseUrl,
            x.IsActive,
            x.UpdatedAt);
}
