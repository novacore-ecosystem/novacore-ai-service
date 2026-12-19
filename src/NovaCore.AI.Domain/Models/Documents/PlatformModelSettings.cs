using NovaCore.AI.Domain.Models.Enums;

namespace NovaCore.AI.Domain.Models.Documents;

/// <summary>
/// Platform default model choice; a change applies to every tenant without a deploy
/// </summary>
public sealed class PlatformModelSettings : Document<string>
{
    /// <summary>Id of the only settings document</summary>
    public const string SingletonId = "default";

    /// <summary>Catalog id of the model used when nothing narrower applies</summary>
    public string DefaultModelId { get; set; } = string.Empty;
    /// <summary>Catalog id of the model used per tier</summary>
    public Dictionary<string, string> TierModels { get; set; } = [];
    /// <summary>Bumped on every change</summary>
    public long Version { get; set; }

    /// <summary>
    /// Picks the model for a tier
    /// </summary>
    /// <param name="tier">Wanted tier</param>
    /// <returns>Catalog id of the tier model, or the default</returns>
    public string ModelFor(ModelTier? tier)
        => tier is not null && TierModels.TryGetValue(tier.Value.ToString(), out var id)
            ? id
            : DefaultModelId;
}
