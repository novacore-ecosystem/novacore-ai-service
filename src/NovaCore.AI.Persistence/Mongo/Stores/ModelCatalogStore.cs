using MongoDB.Driver;

using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.Domain.Models.Documents;

namespace NovaCore.AI.Persistence.Mongo.Stores;

public sealed class ModelCatalogStore(IMongoDatabase database) : IModelCatalogStore
{
    private IMongoCollection<ModelDefinition> Collection
        => database.GetCollection<ModelDefinition>(HostCollections.Models);

    public async Task<ModelDefinition[]> ListAsync(
        bool enabledOnly,
        CancellationToken ct = default)
    {
        var filter = enabledOnly
            ? Builders<ModelDefinition>.Filter.Eq(x => x.Enabled, true)
            : Builders<ModelDefinition>.Filter.Empty;
        var models = await Collection
            .Find(filter)
            .SortBy(x => x.Id)
            .ToListAsync(ct);

        return [.. models];
    }

    public async Task<ModelDefinition?> FindAsync(
        string id,
        CancellationToken ct = default)
        => await Collection
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(ct);

    public async Task UpsertAsync(
        ModelDefinition model,
        CancellationToken ct = default)
    {
        model.Touch();
        await Collection.ReplaceOneAsync(
            x => x.Id == model.Id,
            model,
            new ReplaceOptions
            {
                IsUpsert = true,
            },
            ct);
    }
}
