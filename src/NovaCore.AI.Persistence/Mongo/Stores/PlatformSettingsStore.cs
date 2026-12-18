using MongoDB.Driver;

using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.Domain.Models.Documents;

namespace NovaCore.AI.Persistence.Mongo.Stores;

public sealed class PlatformSettingsStore(IMongoDatabase database) : IPlatformSettingsStore
{
    private IMongoCollection<PlatformModelSettings> Collection
        => database.GetCollection<PlatformModelSettings>(HostCollections.PlatformSettings);

    public async Task<PlatformModelSettings?> GetAsync(CancellationToken ct = default)
        => await Collection
            .Find(x => x.Id == PlatformModelSettings.SingletonId)
            .FirstOrDefaultAsync(ct);

    public async Task SaveAsync(
        PlatformModelSettings settings,
        CancellationToken ct = default)
    {
        settings.Version++;
        settings.Touch();
        await Collection.ReplaceOneAsync(
            x => x.Id == settings.Id,
            settings,
            new ReplaceOptions
            {
                IsUpsert = true,
            },
            ct);
    }
}
