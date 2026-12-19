using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.Jobs;

[DisallowConcurrentExecution]
public sealed class PurgeRemovedDevicesJob(
    AccountStoreDbContext context,
    TimeProvider timeProvider,
    ILogger<PurgeRemovedDevicesJob> logger)
    : IJob
{
    private static readonly TimeSpan RetentionPeriod = TimeSpan.FromMinutes(30);
    private const int BatchSize = 1000;

    public async Task Execute(IJobExecutionContext jobContext)
    {
        var ct = jobContext.CancellationToken;

        try
        {
            var cutoff = timeProvider.GetUtcNow().UtcDateTime - RetentionPeriod;
            var purged = 0;
            var deleted = BatchSize;

            while (deleted == BatchSize)
            {
                deleted = await PurgeStale(cutoff, ct);
                purged += deleted;
            }

            logger.LogInformation("Purged {Count} removed devices older than {Cutoff:o}.", purged, cutoff);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error purging removed devices");
        }
    }

    private Task<int> PurgeStale(DateTime cutoff, CancellationToken ct) =>
        context.RemovedDevice
            .Where(d => d.Created <= cutoff)
            .OrderBy(d => d.Created)
            .Take(BatchSize)
            .ExecuteDeleteAsync(ct);
}
