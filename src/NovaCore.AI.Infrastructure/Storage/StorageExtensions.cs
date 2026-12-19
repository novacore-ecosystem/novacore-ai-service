using NovaCore.AI.Application.Common.Context;

namespace NovaCore.AI.Infrastructure.Storage;

public static class StorageExtensions
{
    /// <summary>
    /// Registers object storage and the context settings
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddObjectStorage(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var context = configuration
            .GetSection(ContextSettings.Section)
            .Get<ContextSettings>() ?? new();
        services.AddSingleton(context);

        services
            .AddOptions<StorageOptions>()
            .Bind(configuration.GetSection(StorageOptions.Section))
            .Validate(
                StorageOptions.IsComplete,
                "Storage is enabled but Endpoint, AccessKey, SecretKey or Bucket is missing.")
            .ValidateOnStart();

        var enabled = configuration.GetValue<bool>("Storage:Enabled");
        if (enabled)
        {
            services.AddSingleton<S3ObjectStorage>();
            services.AddSingleton<IObjectStorage>(sp => sp.GetRequiredService<S3ObjectStorage>());
        }
        else
        {
            services.AddSingleton<IObjectStorage, DisabledObjectStorage>();
        }

        return services;
    }
}
