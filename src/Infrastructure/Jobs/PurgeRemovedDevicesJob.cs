using Application.Abstractions;
using Application.Contracts;
using Domain.Aggregates;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Infrastructure.Jobs;

[DisallowConcurrentExecution]
public sealed class PurgeRemovedDevicesJob(
    IRemovedDeviceRepository removedDeviceRepository,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider,
    ILogger<PurgeRemovedDevicesJob> logger)
    : IJob
{
    public async Task Execute(IJobExecutionContext jobContext)
    {
        var ct = jobContext.CancellationToken;

        try
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var purgeable = await removedDeviceRepository.GetPurgeableAsync(now, ct);

            foreach (var removedDevice in purgeable)
                await removedDeviceRepository.DeleteAsync(removedDevice, ct);

            await unitOfWork.SaveChangesAsync(ct);

            logger.LogInformation("Purged {Count} removed devices older than {RetentionPeriod}.", purgeable.Count, RemovedDevice.RetentionPeriod);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error purging removed devices");
        }
    }
}
