namespace NovaCore.AI.Application.Features.Context.Commands.PurgeExpiredUploads;

public sealed class PurgeExpiredUploadsHandler(
    IContextStore store,
    IObjectStorage storage,
    TimeProvider clock) : ICommandHandler<PurgeExpiredUploadsCommand, int>
{
    public async Task<int> Handle(
        PurgeExpiredUploadsCommand request,
        CancellationToken ct = default)
    {
        const int batch = 100;
        var now = clock.GetUtcNow().UtcDateTime;
        var expired = await store.ListExpiredUploadsAsync(now, batch, ct);
        foreach (var version in expired)
            version.Fail();

        // Metadata first so a crash leaves an orphan object, never a dangling record
        await store.SaveAsync(ct);
        foreach (var version in expired)
            await storage.DeleteAsync(version.StorageKey, ct);

        return expired.Length;
    }
}
