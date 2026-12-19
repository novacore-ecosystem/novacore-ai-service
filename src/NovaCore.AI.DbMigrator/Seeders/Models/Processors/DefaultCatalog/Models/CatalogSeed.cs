using NovaCore.AI.Domain.Models.Enums;

namespace NovaCore.AI.DbMigrator.Seeders.Models.Processors.DefaultCatalog.Models;

public sealed class CatalogSeed
{
    public List<CatalogSeedModel> Models { get; set; } = [];
    public string DefaultModelId { get; set; } = string.Empty;
    public Dictionary<string, string> TierModels { get; set; } = [];
}

public sealed class CatalogSeedModel
{
    public string Provider { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public ModelTier Tier { get; set; }
    public ModelCapabilities Capabilities { get; set; }
    public int ContextWindow { get; set; }
    public int MaxOutputTokens { get; set; }
    public decimal InputPricePerMillion { get; set; }
    public decimal OutputPricePerMillion { get; set; }
    public bool Enabled { get; set; }
}
