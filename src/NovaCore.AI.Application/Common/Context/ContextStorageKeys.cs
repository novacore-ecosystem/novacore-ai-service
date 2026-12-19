namespace NovaCore.AI.Application.Common.Context;

/// <summary>
/// The only place that builds object keys; client text never enters a key
/// </summary>
public static class ContextStorageKeys
{
    /// <summary>
    /// Builds the key of a file version inside a tenant namespace
    /// </summary>
    /// <param name="tenantKey">Tenant key</param>
    /// <param name="fileId">File id</param>
    /// <param name="versionNo">Version number</param>
    /// <returns>The object key</returns>
    public static string ForVersion(
        string tenantKey,
        Guid fileId,
        int versionNo)
        => $"{Prefix(tenantKey)}{fileId:N}/{versionNo}";

    /// <summary>
    /// Prefix shared by every object of a tenant
    /// </summary>
    /// <param name="tenantKey">Tenant key</param>
    /// <returns>The prefix</returns>
    public static string Prefix(string tenantKey)
        => $"tenants/{tenantKey}/context/";

    /// <summary>
    /// Whether a key lies inside a tenant namespace
    /// </summary>
    /// <param name="tenantKey">Tenant key</param>
    /// <param name="key">Object key</param>
    /// <returns>True when inside</returns>
    public static bool Belongs(
        string tenantKey,
        string key)
        => key.StartsWith(Prefix(tenantKey), StringComparison.Ordinal)
            && !key.Contains("..", StringComparison.Ordinal);
}
