using NovaCore.AI.Application.Abstractions.Models;
using NovaCore.AI.Domain.Models;
using NovaCore.AI.Domain.Models.Documents;
using NovaCore.BuildingBlock.Caching;

namespace NovaCore.AI.UnitTests.Support;

public sealed class FakeCatalogStore : IModelCatalogStore
{
    public Dictionary<string, ModelDefinition> Models { get; } = [];

    public Task<ModelDefinition[]> ListAsync(bool enabledOnly, CancellationToken ct = default)
        => Task.FromResult(Models.Values.Where(x => !enabledOnly || x.Enabled).ToArray());

    public Task<ModelDefinition?> FindAsync(string id, CancellationToken ct = default)
        => Task.FromResult(Models.GetValueOrDefault(id));

    public Task UpsertAsync(ModelDefinition model, CancellationToken ct = default)
    {
        Models[model.Id] = model;
        return Task.CompletedTask;
    }
}

public sealed class FakePlatformStore : IPlatformSettingsStore
{
    public PlatformModelSettings? Settings { get; set; }

    public Task<PlatformModelSettings?> GetAsync(CancellationToken ct = default)
        => Task.FromResult(Settings);

    public Task SaveAsync(PlatformModelSettings settings, CancellationToken ct = default)
    {
        Settings = settings;
        return Task.CompletedTask;
    }
}

public sealed class FakeTenantStore : ITenantModelConfigStore
{
    public TenantModelSettings? Settings { get; set; }
    public List<FunctionModelOverride> Overrides { get; } = [];
    public List<ProviderCredential> Credentials { get; } = [];

    public Task<TenantModelSettings?> GetSettingsAsync(CancellationToken ct = default)
        => Task.FromResult(Settings);

    public Task SaveSettingsAsync(TenantModelSettings settings, CancellationToken ct = default)
    {
        Settings = settings;
        return Task.CompletedTask;
    }

    public Task<FunctionModelOverride[]> ListOverridesAsync(CancellationToken ct = default)
        => Task.FromResult(Overrides.ToArray());

    public Task<FunctionModelOverride?> FindOverrideAsync(string application, string feature, CancellationToken ct = default)
        => Task.FromResult(Overrides.FirstOrDefault(x => x.Application == application && x.Feature == feature));

    public Task SaveOverrideAsync(FunctionModelOverride item, CancellationToken ct = default)
    {
        if (!Overrides.Contains(item)) Overrides.Add(item);
        return Task.CompletedTask;
    }

    public Task<bool> DeleteOverrideAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(Overrides.RemoveAll(x => x.Id == id) > 0);

    public Task<ProviderCredential[]> ListCredentialsAsync(CancellationToken ct = default)
        => Task.FromResult(Credentials.ToArray());

    public Task<ProviderCredential?> FindCredentialAsync(string provider, CancellationToken ct = default)
        => Task.FromResult(Credentials.FirstOrDefault(x => x.Provider == provider));

    public Task SaveCredentialAsync(ProviderCredential credential, CancellationToken ct = default)
    {
        if (!Credentials.Contains(credential)) Credentials.Add(credential);
        return Task.CompletedTask;
    }

    public Task<bool> DeleteCredentialAsync(string provider, CancellationToken ct = default)
        => Task.FromResult(Credentials.RemoveAll(x => x.Provider == provider) > 0);
}

/// <summary>
/// Dictionary backed cache that keeps values for the whole test
/// </summary>
public sealed class DictionaryCache : ICacheService
{
    private readonly Dictionary<string, object> _items = [];

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
        => Task.FromResult(_items.TryGetValue(key, out var v) ? (T?)v : default);

    public Task<IDictionary<string, T?>> GetManyAsync<T>(IEnumerable<string> keys, CancellationToken ct = default)
        => throw new NotSupportedException();

    public Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken ct = default)
    {
        _items[key] = value!;
        return Task.CompletedTask;
    }

    public Task SetManyAsync<T>(IDictionary<string, T> items, TimeSpan? expiration = null, CancellationToken ct = default)
        => throw new NotSupportedException();

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        _items.Remove(key);
        return Task.CompletedTask;
    }

    public Task RemoveManyAsync(IEnumerable<string> keys, CancellationToken ct = default)
        => throw new NotSupportedException();

    public Task RemoveByPatternAsync(string pattern, CancellationToken ct = default)
    {
        foreach (var key in _items.Keys.Where(k => k.StartsWith(pattern.TrimEnd('*'))).ToArray())
            _items.Remove(key);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string key, CancellationToken ct = default)
        => Task.FromResult(_items.ContainsKey(key));
}
