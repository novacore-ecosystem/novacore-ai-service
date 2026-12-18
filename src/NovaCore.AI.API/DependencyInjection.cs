using System.Text;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using NovaCore.AI.API.Health;
using NovaCore.AI.API.Security;
using NovaCore.AI.Infrastructure;
using NovaCore.BuildingBlock.MultiTenancy.Web;
using NovaCore.BuildingBlock.Web.Audit;
using NovaCore.BuildingBlock.Web.Cors;
using NovaCore.BuildingBlock.Web.CurrentUser;
using NovaCore.BuildingBlock.Web.ExceptionHandling;
using NovaCore.BuildingBlock.Web.HealthChecks;
using NovaCore.BuildingBlock.Web.Swagger;
using NovaCore.BuildingBlock.Web.Swagger.Configuration;

namespace NovaCore.AI.API;

public static class DependencyInjection
{
    /// <summary>CORS policy of browser callers</summary>
    internal const string CorsPolicy = "browser";

    internal static readonly SwaggerDocOptions SwaggerOptions = new()
    {
        ServiceTitle = "NovaCore AI Service",
        ServiceDescription = "AI models, tenant context, packages and marketplace API",
        RoutePrefix = "/api/ai",
        ContactUrl = "http://localhost:5110",
        UiTitle = "AI Service",
        IncludeJwtBearerAuth = true,
    };

    /// <summary>
    /// Registers the HTTP surface
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    internal static IServiceCollection AddPresentation(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

        services
            .AddExceptionHandling()
            .AddCurrentUser()
            .AddTokenAuthentication(configuration)
            .AddBuildingBlockAuthorization()
            .AddTenantResolution()
            .AddSwaggerDocumentation(SwaggerOptions)
            .AddHttpAuditMetadataProvider(ServiceNames.Self)
            .AddCors(configuration)
            .AddCarter(
                new DependencyContextAssemblyCatalog(
                    typeof(DependencyInjection).Assembly))
            .AddHealthCheckServices();

        services
            .AddHealthChecks()
            .AddCheck<PostgresHealthCheck>("postgres", tags: ["ready"])
            .AddCheck<MongoHealthCheck>("mongodb", tags: ["ready"]);

        return services;
    }

    /// <summary>
    /// Reads the browser origins
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <returns>A collection of origins</returns>
    internal static string[] GetAllowedOrigins(IConfiguration configuration)
        => configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

    /// <summary>
    /// Validates access tokens
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddTokenAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Section))
            .Validate(
                JwtSettings.IsComplete,
                "Jwt needs SecretKey of at least 32 characters, Issuer and Audience.")
            .ValidateOnStart();

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer();
        services
            .AddOptions<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtSettings>>((bearer, jwt) =>
            {
                var settings = jwt.Value;
                bearer.TokenValidationParameters.IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(settings.SecretKey));
                bearer.TokenValidationParameters.ValidIssuer = settings.Issuer;
                bearer.TokenValidationParameters.ValidAudience = settings.Audience;
                bearer.TokenValidationParameters.ValidateIssuerSigningKey = true;
                bearer.TokenValidationParameters.ClockSkew = TimeSpan.Zero;
            });

        return services;
    }

    /// <summary>
    /// Allows the configured browser origins; none means no cross-origin access
    /// </summary>
    /// <param name="services">Service collection</param>
    /// <param name="configuration">Configuration</param>
    /// <returns>The same collection</returns>
    private static IServiceCollection AddCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var origins = GetAllowedOrigins(configuration);

        return origins.Length == 0
            ? services.AddCors()
            : services.AddCorsPolicy(CorsPolicy, origins);
    }
}
