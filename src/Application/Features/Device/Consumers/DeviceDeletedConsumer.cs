using Application.Abstractions;
using Application.Contracts;
using Cendrite.Message.Contracts.Messages.Device;
using Domain.Aggregates;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Application.Features.Device.Consumers;

public sealed class DeviceDeletedConsumer(
    IRemovedDeviceRepository removedDeviceRepository,
    IUnitOfWork unitOfWork,
    ILogger<DeviceDeletedConsumer> logger)
    : IConsumer<DeviceDeletedMessage>
{
    public async Task Consume(ConsumeContext<DeviceDeletedMessage> context)
    {
        try
        {
            if (await removedDeviceRepository.GetByIdAsync(context.Message.DeviceId, context.CancellationToken) is not null)
                return;

            await removedDeviceRepository.CreateAsync(new RemovedDevice(context.Message.DeviceId), context.CancellationToken);
            await unitOfWork.SaveChangesAsync(context.CancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "An exception occured while trying to process device deleted event");
            throw;
        }
    }
}
