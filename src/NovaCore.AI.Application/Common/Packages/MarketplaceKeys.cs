namespace NovaCore.AI.Application.Common.Packages;

/// <summary>
/// The only place that builds marketplace object keys
/// </summary>
public static class MarketplaceKeys
{
    /// <summary>
    /// Builds the key of one asset of a package version
    /// </summary>
    /// <param name="packageId">Package</param>
    /// <param name="version">Version text</param>
    /// <param name="index">Position in the manifest</param>
    /// <returns>The object key</returns>
    public static string ForAsset(
        Guid packageId,
        string version,
        int index)
        => $"marketplace/{packageId:N}/{version}/{index}";
}
