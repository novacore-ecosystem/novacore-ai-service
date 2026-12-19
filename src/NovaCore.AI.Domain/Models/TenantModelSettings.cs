using NovaCore.AI.Domain.Models.Enums;

namespace NovaCore.AI.Domain.Models;

/// <summary>
/// Tenant wide model defaults; one row per tenant database
/// </summary>
public sealed class TenantModelSettings : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Id of the only row</summary>
    public static readonly Guid SingletonId = Guid.Empty;

    /// <summary>Default provider, null to follow the platform</summary>
    public string? DefaultProvider { get; private set; }
    /// <summary>Default model of that provider</summary>
    public string? DefaultModel { get; private set; }
    /// <summary>Who owns the key behind the default model</summary>
    public CredentialSource DefaultCredentialSource { get; private set; } = CredentialSource.Platform;
    /// <summary>Tier used when no model is named</summary>
    public ModelTier? DefaultTier { get; private set; }

    private TenantModelSettings()
    {
    }

    /// <summary>
    /// Creates empty settings that follow the platform
    /// </summary>
    /// <returns>The settings</returns>
    public static TenantModelSettings CreateEmpty()
        => new()
        {
            Id = SingletonId,
        };

    /// <summary>
    /// Replaces the defaults
    /// </summary>
    /// <param name="provider">Provider key</param>
    /// <param name="model">Model name</param>
    /// <param name="source">Credential source</param>
    /// <param name="tier">Tier policy</param>
    public void Change(
        string? provider,
        string? model,
        CredentialSource source,
        ModelTier? tier)
    {
        var hasProvider = !string.IsNullOrWhiteSpace(provider);
        var hasModel = !string.IsNullOrWhiteSpace(model);
        if (hasProvider != hasModel)
            throw ExceptionFactory.InvalidState("Provider and model are set together.");

        DefaultProvider = hasProvider ? Slugs.Key(provider, "Provider") : null;
        DefaultModel = hasModel ? model!.Trim() : null;
        DefaultCredentialSource = source;
        DefaultTier = tier;
        Touch();
    }
}
