using MediatR;
using NovaCore.AI.Application.Features.Context.Commands.PurgeDeletedFiles;
using NovaCore.AI.Application.Features.Context.Commands.PurgeExpiredUploads;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using NovaCore.AI.Application.Common.Context;
using NovaCore.AI.Infrastructure.Tenancy;

namespace NovaCore.AI.Infrastructure.Jobs;

/// <summary>
/// Periodically gives up expired uploads and purges deleted files, for the host and every tenant
/// </summary>
public sealed class ContextPurgeWorker(
    ITenantRunner tenantRunner,
    IOptions<JobSettings> settings,
    ILogger<ContextPurgeWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(settings.Value.PurgeInterval);
        while (await WaitAsync(timer, stoppingToken))
        {
            try
            {
                await PurgeAllAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Context purge run failed");
            }
        }
    }

    private async Task PurgeAllAsync(CancellationToken ct)
    {
        var tenantIds = await tenantRunner.ListAsync(ct);
        foreach (var tenantId in tenantIds)
        {
            await tenantRunner.RunAsync(
                tenantId,
                async (scope, token) =>
                {
                    var sender = scope.GetRequiredService<ISender>();
                    var uploads = await sender.Send(new PurgeExpiredUploadsCommand(), token);
                    var files = await sender.Send(new PurgeDeletedFilesCommand(), token);
                    if (uploads + files > 0)
                        logger.LogInformation("Purged {Uploads} uploads and {Files} files for tenant {TenantId}",
                            uploads,
                            files,
                            tenantId);
                },
                ct);
        }
    }

    private static async Task<bool> WaitAsync(
        PeriodicTimer timer,
        CancellationToken ct)
    {
        try
        {
            return await timer.WaitForNextTickAsync(ct);
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }
}
