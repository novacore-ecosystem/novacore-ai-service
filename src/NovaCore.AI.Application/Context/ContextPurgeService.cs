using NovaCore.AI.Domain.Context.Enums;

namespace NovaCore.AI.Application.Context;

/// <summary>
/// Cleans up what an interrupted or abandoned operation left behind
/// </summary>
/// <remarks>
/// Metadata is saved first and the object is removed after, so a crash leaves an orphan object at worst, never a record that points nowhere.
/// </remarks>
public sealed class ContextPurgeService(
    IContextStore store,
    IObjectStorage storage,
    ContextSettings settings,
    TimeProvider clock)
{
    private const int _batch = 100;

    public async Task<int> PurgeExpiredUploadsAsync(CancellationToken ct = default)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var expired = await store.ListExpiredUploadsAsync(now, _batch, ct);
        foreach (var version in expired)
            version.Fail();

        await store.SaveAsync(ct);
        foreach (var version in expired)
            await storage.DeleteAsync(version.StorageKey, ct);

        return expired.Length;
    }

    public async Task<int> PurgeDeletedFilesAsync(CancellationToken ct = default)
    {
        var before = clock.GetUtcNow().UtcDateTime - settings.DeletedRetention;
        var files = await store.ListDeletedFilesAsync(before, _batch, ct);
        if (files.Length == 0) return 0;

        var ids = files.Select(x => x.Id).ToArray();
        var versions = await store.ListVersionsOfFilesAsync(ids, ct);
        var keys = versions.Select(x => x.StorageKey).ToArray();

        foreach (var version in versions)
            store.Remove(version);

        foreach (var file in files)
            store.Remove(file);

        await store.SaveAsync(ct);
        foreach (var key in keys)
            await storage.DeleteAsync(key, ct);

        return files.Length;
    }
}
