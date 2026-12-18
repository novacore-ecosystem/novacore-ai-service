namespace NovaCore.AI.Application.Models.Resolution;

/// <summary>
/// The one place that picks a provider and model
/// </summary>
/// <remarks>
/// A level that names something unusable fails the request; it never falls through to a cheaper or dearer choice.
/// </remarks>
public sealed class ModelResolver(
    ModelConfigCache configCache,
    IPlatformCredentials platformCredentials) : IModelResolver
{
    private const string _anyFeature = "*";

    public async Task<ResolvedModel> ResolveAsync(
        ModelRequest request,
        CancellationToken ct = default)
    {
        var platform = await configCache.GetPlatformAsync(ct)
            ?? throw new BadRequestException("The platform has no default model configured.");
        var tenant = await configCache.GetTenantAsync(ct);

        var application = request.Application.Trim().ToLowerInvariant();
        var feature = request.Feature.Trim().ToLowerInvariant();
        var choice = FindChoice(
            tenant,
            application,
            feature);

        var (level, wanted) = choice is not null
            ? (ConfigLevel.Function, ToWanted(choice))
            : TenantOrPlatform(tenant);
        var modelId = PickModelId(
            wanted,
            platform,
            request.Tier);
        var model = platform.Models.GetValueOrDefault(modelId)
            ?? throw new BadRequestException($"Model '{modelId}' is not in the catalog.");
        EnsureUsable(
            model,
            request.Required);
        EnsureCredential(
            model,
            wanted.CredentialSource,
            tenant);

        return new ResolvedModel(
            model.Id,
            model.Provider,
            model.Model,
            model.Tier,
            wanted.CredentialSource,
            level);
    }

    private static FunctionChoice? FindChoice(
        TenantSnapshot tenant,
        string application,
        string feature)
        => tenant.Overrides.FirstOrDefault(x => x.Application == application && x.Feature == feature)
            ?? tenant.Overrides.FirstOrDefault(x => x.Application == application && x.Feature == _anyFeature);

    private static Wanted ToWanted(FunctionChoice choice)
        => new(
            choice.Provider,
            choice.Model,
            choice.Tier,
            choice.CredentialSource);

    private static (ConfigLevel, Wanted) TenantOrPlatform(TenantSnapshot tenant)
    {
        var defaults = tenant.Defaults;
        var hasTenantChoice = defaults is not null
            && (defaults.Model is not null || defaults.Tier is not null);
        if (!hasTenantChoice)
            return (ConfigLevel.Platform, new Wanted(null, null, null, CredentialSource.Platform));

        return (ConfigLevel.Tenant, new Wanted(
            defaults!.Provider,
            defaults.Model,
            defaults.Tier,
            defaults.CredentialSource));
    }

    private static string PickModelId(
        Wanted wanted,
        PlatformSnapshot platform,
        ModelTier? requestTier)
    {
        var hasModel = wanted.Provider is not null && wanted.Model is not null;
        if (hasModel)
            return ModelDefinition.BuildId(wanted.Provider!, wanted.Model!);

        return platform.ModelFor(wanted.Tier ?? requestTier);
    }

    private static void EnsureUsable(
        ModelInfo model,
        ModelCapabilities required)
    {
        if (!model.Enabled)
            throw new BadRequestException($"Model '{model.Id}' is disabled.");

        var supportsAll = (model.Capabilities & required) == required;
        if (!supportsAll)
            throw new BadRequestException($"Model '{model.Id}' lacks the capabilities {required}.");
    }

    private void EnsureCredential(
        ModelInfo model,
        CredentialSource source,
        TenantSnapshot tenant)
    {
        var hasKey = source == CredentialSource.Platform
            ? platformCredentials.Find(model.Provider) is not null
            : tenant.CredentialProviders.Contains(model.Provider);
        if (!hasKey)
            throw new BadRequestException($"No {source} credential for provider '{model.Provider}'.");
    }

    private sealed record Wanted(
        string? Provider,
        string? Model,
        ModelTier? Tier,
        CredentialSource CredentialSource);
}
