namespace NovaCore.AI.Application.Abstractions.Models;

public interface IModelResolver
{
    /// <summary>
    /// Picks the model for a feature: function override, then tenant default, then platform default
    /// </summary>
    /// <param name="request">What the feature needs</param>
    /// <returns>The model, who pays and which level decided</returns>
    Task<ResolvedModel> ResolveAsync(
        ModelRequest request,
        CancellationToken ct = default);
}

public sealed record ModelRequest(
    string Application,
    string Feature,
    ModelCapabilities Required = ModelCapabilities.Chat,
    ModelTier? Tier = null);

public enum ConfigLevel
{
    Function = 1,
    Tenant = 2,
    Platform = 3,
}

public sealed record ResolvedModel(
    string ModelId,
    string Provider,
    string Model,
    ModelTier Tier,
    CredentialSource CredentialSource,
    ConfigLevel Level);
