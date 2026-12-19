namespace NovaCore.AI.Application.Abstractions.Models;

public interface IPlatformSettingsStore
{
    /// <summary>
    /// Reads the platform defaults
    /// </summary>
    /// <returns>The settings, or null before the first save</returns>
    Task<PlatformModelSettings?> GetAsync(CancellationToken ct = default);

    /// <summary>
    /// Saves the platform defaults and bumps the version
    /// </summary>
    /// <param name="settings">Settings</param>
    Task SaveAsync(
        PlatformModelSettings settings,
        CancellationToken ct = default);
}
