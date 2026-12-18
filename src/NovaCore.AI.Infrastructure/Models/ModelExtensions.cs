using NovaCore.AI.Infrastructure.Models.Configuration;
using NovaCore.AI.Infrastructure.Models.Providers;

namespace NovaCore.AI.Infrastructure.Models;

public static class ModelExtensions
{
    /// <summary>
    /// Registers providers, platform keys and credential encryption
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddAiModels(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AiPlatformOptions>(
            configuration.GetSection(AiPlatformOptions.Section));
        services
            .AddOptions<CredentialEncryptionOptions>()
            .Bind(configuration.GetSection(CredentialEncryptionOptions.Section))
            .Validate(
                CredentialEncryptionOptions.IsValid,
                "AiCredentials:EncryptionKey must be a base64 encoded 256-bit key.")
            .ValidateOnStart();

        services.AddSingleton<ISecretProtector, SecretProtector>();
        services.AddSingleton<IPlatformCredentials, PlatformCredentials>();
        services.AddHttpClient<OpenAiCompatibleProvider>(client => client.Timeout = TimeSpan.FromSeconds(120));
        services.AddTransient<IAiProvider>(sp => sp.GetRequiredService<OpenAiCompatibleProvider>());
        services.AddSingleton<IAiProvider, MockAiProvider>();

        return services;
    }
}
