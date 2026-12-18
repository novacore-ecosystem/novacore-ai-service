using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.Extensions.Logging;

using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.DbMigrator.Seeders.Models.Processors.DefaultCatalog.Models;
using NovaCore.AI.Domain.Models.Documents;

namespace NovaCore.AI.DbMigrator.Seeders.Models.Processors.DefaultCatalog;

/// <summary>
/// Adds the starting model catalog and platform defaults
/// </summary>
/// <remarks>
/// Only missing entries are added, so operator edits survive every run.
/// </remarks>
public sealed class DefaultCatalogProcessor(
    IModelCatalogStore catalogStore,
    IPlatformSettingsStore settingsStore,
    ILogger<DefaultCatalogProcessor> logger)
{
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public async Task RunAsync(CancellationToken ct = default)
    {
        var seed = await ReadSeedAsync(ct);

        foreach (var item in seed.Models)
        {
            var id = ModelDefinition.BuildId(item.Provider, item.Model);
            var existing = await catalogStore.FindAsync(id, ct);
            if (existing is not null) continue;

            var model = new ModelDefinition
            {
                Id = id,
                Provider = item.Provider,
                Model = item.Model,
                DisplayName = item.DisplayName,
                Tier = item.Tier,
                Capabilities = item.Capabilities,
                ContextWindow = item.ContextWindow,
                MaxOutputTokens = item.MaxOutputTokens,
                InputPricePerMillion = item.InputPricePerMillion,
                OutputPricePerMillion = item.OutputPricePerMillion,
                Enabled = item.Enabled,
            };
            await catalogStore.UpsertAsync(model, ct);
            logger.LogInformation("Seeded model {ModelId}", id);
        }

        var settings = await settingsStore.GetAsync(ct);
        if (settings is not null) return;

        await settingsStore.SaveAsync(
            new PlatformModelSettings
            {
                Id = PlatformModelSettings.SingletonId,
                DefaultModelId = seed.DefaultModelId,
                TierModels = seed.TierModels,
            },
            ct);
        logger.LogInformation("Seeded platform model defaults");
    }

    private static async Task<CatalogSeed> ReadSeedAsync(CancellationToken ct)
    {
        var folder = Path.Combine(
            AppContext.BaseDirectory,
            "Seeders",
            "Models",
            "Processors",
            "DefaultCatalog",
            "Seeds");
        var file = Directory
            .EnumerateFiles(folder, "*.seed.json")
            .Order()
            .Last();
        await using var stream = File.OpenRead(file);

        return await JsonSerializer.DeserializeAsync<CatalogSeed>(stream, _json, ct)
            ?? throw new InvalidOperationException($"Seed file {file} is empty.");
    }
}
