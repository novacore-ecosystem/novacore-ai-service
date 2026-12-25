using NovaCore.AI.Infrastructure.ExternalApis.OpenAi.Interceptors;

namespace NovaCore.AI.Infrastructure.ExternalApis.OpenAi;

public static class OpenAiExtensions
{
    /// <summary>
    /// Registers the chat client with its raw-log handler and the provider
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <returns>The same collection</returns>
    public static IServiceCollection AddOpenAi(this IServiceCollection services)
    {
        services.AddTransient<OpenAiRawLogHandler>();
        services
            .AddHttpClient(OpenAiConstants.ClientName, client => client.Timeout = TimeSpan.FromSeconds(120))
            .AddHttpMessageHandler<OpenAiRawLogHandler>();

        services.AddTransient<OpenAiService>();
        services.AddTransient<IOpenAiService>(provider => provider.GetRequiredService<OpenAiService>());
        services.AddTransient<IAiProvider>(provider => provider.GetRequiredService<OpenAiService>());

        return services;
    }
}
