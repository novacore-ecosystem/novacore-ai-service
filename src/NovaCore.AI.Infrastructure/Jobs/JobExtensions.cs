using Microsoft.Extensions.Hosting;

namespace NovaCore.AI.Infrastructure.Jobs;

public static class JobExtensions
{
    /// <summary>
    /// Registers scheduled work; disabled settings register nothing
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddJobs(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var section = configuration.GetSection(JobSettings.Section);
        services.Configure<JobSettings>(section);

        var settings = section.Get<JobSettings>() ?? new();
        if (settings.Enabled)
            services.AddHostedService<ContextPurgeWorker>();

        return services;
    }
}
