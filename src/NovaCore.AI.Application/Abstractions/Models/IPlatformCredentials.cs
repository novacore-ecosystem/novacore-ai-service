namespace NovaCore.AI.Application.Abstractions.Models;

public interface IPlatformCredentials
{
    /// <summary>
    /// Finds the platform key of a provider
    /// </summary>
    /// <param name="provider">Provider key</param>
    /// <returns>The access, or null when the platform has none</returns>
    ProviderAccess? Find(string provider);
}
