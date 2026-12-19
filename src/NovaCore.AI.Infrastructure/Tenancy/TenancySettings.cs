namespace NovaCore.AI.Infrastructure.Tenancy;

public sealed class TenancySettings
{
    /// <summary>Configuration section name</summary>
    public const string Section = "MultiTenancy";

    /// <summary>Whether tenants are read from the tenant service; off serves the host only</summary>
    public bool Enabled { get; set; }
    /// <summary>Address of the tenant service</summary>
    public string TenantServiceAddress { get; set; } = string.Empty;
    /// <summary>Key this service proves itself with</summary>
    public string ServiceKey { get; set; } = string.Empty;
}
