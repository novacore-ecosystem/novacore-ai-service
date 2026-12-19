namespace NovaCore.AI.Persistence.Mongo;

/// <summary>
/// Names of the shared host collections
/// </summary>
public static class HostCollections
{
    /// <summary>Platform model catalog</summary>
    public const string Models = "ai_models";
    /// <summary>Platform default model settings</summary>
    public const string PlatformSettings = "ai_platform_settings";
    /// <summary>Shared marketplace packages</summary>
    public const string Packages = "ai_packages";
    /// <summary>Immutable package versions</summary>
    public const string PackageVersions = "ai_package_versions";
    /// <summary>Access requests between tenants</summary>
    public const string AccessRequests = "ai_access_requests";
}
