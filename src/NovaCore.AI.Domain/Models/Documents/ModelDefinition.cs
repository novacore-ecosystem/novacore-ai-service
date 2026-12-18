using NovaCore.AI.Domain.Models.Enums;

namespace NovaCore.AI.Domain.Models.Documents;

/// <summary>
/// A model of the platform catalog, shared by every tenant
/// </summary>
public sealed class ModelDefinition : Document<string>
{
    /// <summary>Provider key such as openai</summary>
    public string Provider { get; set; } = string.Empty;
    /// <summary>Model name at the provider</summary>
    public string Model { get; set; } = string.Empty;
    /// <summary>Label shown to people</summary>
    public string DisplayName { get; set; } = string.Empty;
    /// <summary>Cost and quality class</summary>
    public ModelTier Tier { get; set; }
    /// <summary>What the model can do</summary>
    public ModelCapabilities Capabilities { get; set; }
    /// <summary>Largest input in tokens</summary>
    public int ContextWindow { get; set; }
    /// <summary>Largest output in tokens</summary>
    public int MaxOutputTokens { get; set; }
    /// <summary>Price of one million input tokens</summary>
    public decimal InputPricePerMillion { get; set; }
    /// <summary>Price of one million output tokens</summary>
    public decimal OutputPricePerMillion { get; set; }
    /// <summary>Whether the model can be selected</summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// Builds the catalog id of a model
    /// </summary>
    /// <param name="provider">Provider key</param>
    /// <param name="model">Model name</param>
    /// <returns>The id</returns>
    public static string BuildId(
        string provider,
        string model)
        => $"{provider.Trim().ToLowerInvariant()}/{model.Trim()}";

    /// <summary>
    /// Whether the model offers every capability asked for
    /// </summary>
    /// <param name="required">Required capabilities</param>
    /// <returns>True when all are offered</returns>
    public bool Supports(ModelCapabilities required)
        => (Capabilities & required) == required;
}
