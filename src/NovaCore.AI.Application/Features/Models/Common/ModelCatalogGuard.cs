namespace NovaCore.AI.Application.Features.Models.Common;

public sealed class ModelCatalogGuard(IModelCatalogStore catalogStore)
{
    /// <summary>
    /// Checks that a provider and model pair is an enabled catalog entry; both null means platform choice
    /// </summary>
    /// <param name="provider">Provider key</param>
    /// <param name="model">Model name</param>
    public async Task EnsureAsync(
        string? provider,
        string? model,
        CancellationToken ct = default)
    {
        if (provider is null || model is null) return;

        var id = ModelDefinition.BuildId(provider, model);
        var found = await catalogStore.FindAsync(id, ct)
            ?? throw new BadRequestException($"Model '{id}' is not in the catalog.");
        if (!found.Enabled)
            throw new BadRequestException($"Model '{id}' is disabled.");
    }
}
