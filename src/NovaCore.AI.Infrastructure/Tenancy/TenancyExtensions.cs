using NovaCore.BuildingBlock.Caching.Redis.DependencyInjection;
using NovaCore.BuildingBlock.Infrastructure.Security.Encryption;
using NovaCore.BuildingBlock.MultiTenancy;
using NovaCore.BuildingBlock.MultiTenancy.Configuration;
using NovaCore.BuildingBlock.MultiTenancy.Grpc;
using NovaCore.BuildingBlock.MultiTenancy.Grpc.Configuration;
using NovaCore.AI.Application.Abstractions.Tenancy;

namespace NovaCore.AI.Infrastructure.Tenancy;

public static class TenancyExtensions
{
    /// <summary>
    /// Registers multi-tenancy; call it before anything that opens a tenant database
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddTenancy(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var settings = configuration
            .GetSection(TenancySettings.Section)
            .Get<TenancySettings>() ?? new();
        services.Configure<TenancySettings>(
            configuration.GetSection(TenancySettings.Section));

        var options = new MultiTenancyOptions
        {
            ServiceName = ServiceNames.Self,
            Mode = settings.Enabled
                ? TenantMode.Optional
                : TenantMode.HostOnly,
        };
        services.AddMultiTenancy(options);
        services.AddSingleton<ITenantRunner, TenantRunner>();
        services.AddScoped<ITenantContext, TenantContext>();

        if (settings.Enabled)
            services.AddTenantStore(configuration, settings);

        return services;
    }

    /// <summary>
    /// Reads tenants from the tenant service, caching them in Redis when configured
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="settings">Tenancy settings</param>
    private static void AddTenantStore(
        this IServiceCollection services,
        IConfiguration configuration,
        TenancySettings settings)
    {
        var redis = configuration.GetSection("Redis");
        if (!string.IsNullOrWhiteSpace(redis["ConnectionString"]))
            services.AddRedisCache(options => redis.Bind(options));

        var key = SecretCipher.ParseKey(
            configuration["Encryption:DistributionKey"]);
        var options = new GrpcTenantStoreOptions
        {
            Address = settings.TenantServiceAddress,
            ServiceKey = settings.ServiceKey,
            DecryptSecret = cipher => SecretCipher.Decrypt(cipher, key),
        };
        services.AddGrpcTenantStore(options);
    }
}
