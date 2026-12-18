using NovaCore.AI.Application.Context.Dtos;

namespace NovaCore.AI.Application.Context;

/// <summary>
/// Runs one operation over many items; each item succeeds or fails on its own
/// </summary>
public sealed class ContextBulkService(
    ContextFolderService folders,
    ContextFileService files,
    IContextStore store)
{
    public Task<BulkItemResult[]> MoveAsync(
        IReadOnlyCollection<BulkItem> items,
        Guid? targetFolderId,
        CancellationToken ct = default)
        => RunAsync(
            items,
            (item, token) => item.IsFolder
                ? folders.MoveAsync(item.Id, targetFolderId, token)
                : files.MoveAsync(item.Id, targetFolderId, token),
            ct);

    public Task<BulkItemResult[]> DeleteAsync(
        IReadOnlyCollection<BulkItem> items,
        CancellationToken ct = default)
        => RunAsync(
            items,
            (item, token) => item.IsFolder
                ? folders.DeleteAsync(item.Id, token)
                : files.DeleteAsync(item.Id, token),
            ct);

    private async Task<BulkItemResult[]> RunAsync(
        IReadOnlyCollection<BulkItem> items,
        Func<BulkItem, CancellationToken, Task> operation,
        CancellationToken ct)
    {
        if (items.Count is 0 or > 200)
            throw new BadRequestException("Send between 1 and 200 items.");

        var results = new List<BulkItemResult>();
        foreach (var item in items.DistinctBy(x => (x.Id, x.IsFolder)))
        {
            try
            {
                await operation(item, ct);
                results.Add(new BulkItemResult(item.Id, item.IsFolder, true, null));
            }
            catch (Exception ex) when (ex is NovaCore.BuildingBlock.Application.Exceptions.ApplicationException or NovaCore.BuildingBlock.Domain.Exceptions.DomainException)
            {
                store.Reset();
                results.Add(new BulkItemResult(item.Id, item.IsFolder, false, ex.Message));
            }
        }

        return [.. results];
    }
}
