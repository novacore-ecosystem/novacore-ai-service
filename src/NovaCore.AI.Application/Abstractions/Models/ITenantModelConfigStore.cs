namespace NovaCore.AI.Application.Abstractions.Models;

public interface ITenantModelConfigStore
{
    /// <summary>
    /// Reads the tenant defaults
    /// </summary>
    /// <returns>The settings, or null before the first save</returns>
    Task<TenantModelSettings?> GetSettingsAsync(CancellationToken ct = default);

    /// <summary>
    /// Saves the tenant defaults
    /// </summary>
    /// <param name="settings">Settings</param>
    Task SaveSettingsAsync(
        TenantModelSettings settings,
        CancellationToken ct = default);

    /// <summary>
    /// Lists function overrides
    /// </summary>
    /// <returns>A collection of overrides</returns>
    Task<FunctionModelOverride[]> ListOverridesAsync(CancellationToken ct = default);

    /// <summary>
    /// Finds the override of a feature
    /// </summary>
    /// <param name="application">Application key</param>
    /// <param name="feature">Feature key</param>
    /// <returns>The override, or null</returns>
    Task<FunctionModelOverride?> FindOverrideAsync(
        string application,
        string feature,
        CancellationToken ct = default);

    /// <summary>
    /// Saves an override, new or changed
    /// </summary>
    /// <param name="item">Override</param>
    Task SaveOverrideAsync(
        FunctionModelOverride item,
        CancellationToken ct = default);

    /// <summary>
    /// Removes an override
    /// </summary>
    /// <param name="id">Override id</param>
    /// <returns>True when it existed</returns>
    Task<bool> DeleteOverrideAsync(
        Guid id,
        CancellationToken ct = default);

    /// <summary>
    /// Lists credentials of the tenant
    /// </summary>
    /// <returns>A collection of credentials</returns>
    Task<ProviderCredential[]> ListCredentialsAsync(CancellationToken ct = default);

    /// <summary>
    /// Finds the credential of a provider
    /// </summary>
    /// <param name="provider">Provider key</param>
    /// <returns>The credential, or null</returns>
    Task<ProviderCredential?> FindCredentialAsync(
        string provider,
        CancellationToken ct = default);

    /// <summary>
    /// Saves a credential, new or changed
    /// </summary>
    /// <param name="credential">Credential</param>
    Task SaveCredentialAsync(
        ProviderCredential credential,
        CancellationToken ct = default);

    /// <summary>
    /// Removes the credential of a provider
    /// </summary>
    /// <param name="provider">Provider key</param>
    /// <returns>True when it existed</returns>
    Task<bool> DeleteCredentialAsync(
        string provider,
        CancellationToken ct = default);
}
