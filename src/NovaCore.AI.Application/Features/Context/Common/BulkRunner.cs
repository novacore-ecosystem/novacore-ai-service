using NovaCore.AI.Application.Features.Context.DTOs;

namespace NovaCore.AI.Application.Features.Context.Common;

/// <summary>
/// Runs one operation over many items; each item succeeds or fails on its own
/// </summary>
public static class BulkRunner
{
    private const int _maxItems = 200;

    public static async Task<BulkItemResult[]> RunAsync(
        IReadOnlyCollection<BulkItem> items,
        IContextStore store,
        Func<BulkItem, CancellationToken, Task> operation,
        CancellationToken ct)
    {
        if (items.Count is 0 or > _maxItems)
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
