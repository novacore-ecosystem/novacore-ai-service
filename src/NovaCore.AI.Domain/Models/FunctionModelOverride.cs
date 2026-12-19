using NovaCore.AI.Domain.Models.Enums;

namespace NovaCore.AI.Domain.Models;

/// <summary>
/// Model choice of one application feature; beats the tenant defaults
/// </summary>
public sealed class FunctionModelOverride : AggregateRoot<Guid>, IAuditable
{
    /// <summary>Feature value that covers every feature of an application</summary>
    public const string AnyFeature = "*";

    /// <summary>Application or module key</summary>
    public string Application { get; private set; } = string.Empty;
    /// <summary>Feature or task category key</summary>
    public string Feature { get; private set; } = string.Empty;
    /// <summary>Preferred provider, null to follow the tenant</summary>
    public string? Provider { get; private set; }
    /// <summary>Preferred model of that provider</summary>
    public string? Model { get; private set; }
    /// <summary>Who owns the key behind the model</summary>
    public CredentialSource CredentialSource { get; private set; }
    /// <summary>Tier used when no model is named</summary>
    public ModelTier? Tier { get; private set; }

    private FunctionModelOverride()
    {
    }

    /// <summary>
    /// Creates an override
    /// </summary>
    /// <param name="application">Application key</param>
    /// <param name="feature">Feature key</param>
    /// <param name="provider">Provider key</param>
    /// <param name="model">Model name</param>
    /// <param name="source">Credential source</param>
    /// <param name="tier">Tier policy</param>
    /// <returns>The override</returns>
    public static FunctionModelOverride Create(
        string application,
        string feature,
        string? provider,
        string? model,
        CredentialSource source,
        ModelTier? tier)
    {
        var item = new FunctionModelOverride
        {
            Id = Guid.CreateVersion7(),
            Application = Slugs.Key(application, "Application"),
            Feature = feature?.Trim() == AnyFeature ? AnyFeature : Slugs.Key(feature, "Feature"),
        };
        item.Change(
            provider,
            model,
            source,
            tier);

        return item;
    }

    /// <summary>
    /// Replaces the choice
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

        if (!hasModel && tier is null)
            throw ExceptionFactory.InvalidState("Name a model or a tier.");

        Provider = hasProvider ? Slugs.Key(provider, "Provider") : null;
        Model = hasModel ? model!.Trim() : null;
        CredentialSource = source;
        Tier = tier;
        Touch();
    }
}
