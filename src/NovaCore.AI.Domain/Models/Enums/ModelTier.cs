namespace NovaCore.AI.Domain.Models.Enums;

public enum ModelTier
{
    /// <summary>Lowest cost, for simple questions</summary>
    Economy = 1,
    /// <summary>Balanced cost and quality</summary>
    Standard = 2,
    /// <summary>Higher quality for editing and care work</summary>
    Advanced = 3,
    /// <summary>Best available, for complex generation</summary>
    Premium = 4,
}
