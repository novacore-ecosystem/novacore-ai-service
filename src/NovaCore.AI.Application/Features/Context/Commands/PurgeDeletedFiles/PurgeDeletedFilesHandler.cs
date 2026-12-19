using NovaCore.AI.Application.Common.Context;

namespace NovaCore.AI.Application.Features.Context.Commands.PurgeDeletedFiles;

public sealed class PurgeDeletedFilesHandler(
    IContextStore store,
    IObjectStorage storage,
    ContextSettings settings,
    TimeProvider clock) : ICommandHandler<PurgeDeletedFilesCommand, int>
{
    public async Task<int> Handle(
        PurgeDeletedFilesCommand request,
        CancellationToken ct = default)
    {
        const int batch = 100;
        var before = clock.GetUtcNow().UtcDateTime - settings.DeletedRetention;
        var files = await store.ListDeletedFilesAsync(before, batch, ct);
        if (files.Length == 0) return 0;

        var ids = files.Select(x => x.Id).ToArray();
        var versions = await store.ListVersionsOfFilesAsync(ids, ct);
        var keys = versions.Select(x => x.StorageKey).ToArray();

        foreach (var version in versions)
            store.Remove(version);

        foreach (var file in files)
            store.Remove(file);

        // Metadata first so a crash leaves an orphan object, never a dangling record
        await store.SaveAsync(ct);
        foreach (var key in keys)
            await storage.DeleteAsync(key, ct);

        return files.Length;
    }
}
