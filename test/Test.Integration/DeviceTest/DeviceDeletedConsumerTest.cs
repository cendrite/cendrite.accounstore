using Application.Abstractions;
using Application.Contracts;
using Application.Features.Device.Consumers;
using Cendrite.Message.Contracts.Messages.Device;
using FakeItEasy;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Test.Integration.Setup;

namespace Test.Integration.DeviceTest;

public class DeviceDeletedConsumerTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    private DeviceDeletedConsumer NewConsumer()
    {
        var provider = Services.CreateScope().ServiceProvider;
        return new DeviceDeletedConsumer(
            provider.GetRequiredService<IRemovedDeviceRepository>(),
            provider.GetRequiredService<IUnitOfWork>(),
            NullLogger<DeviceDeletedConsumer>.Instance);
    }

    private static ConsumeContext<DeviceDeletedMessage> Context(Guid deviceId)
    {
        var context = A.Fake<ConsumeContext<DeviceDeletedMessage>>();
        A.CallTo(() => context.Message).Returns(new DeviceDeletedMessage { CorrelationId = Guid.NewGuid(), DeviceId = deviceId });
        A.CallTo(() => context.CancellationToken).Returns(CancellationToken.None);
        return context;
    }

    [Fact]
    public async Task Consume_Should_Record_The_Removed_Device_Once()
    {
        var deviceId = Guid.NewGuid();

        await NewConsumer().Consume(Context(deviceId));
        await NewConsumer().Consume(Context(deviceId));

        (await Db.RemovedDevice.AsNoTracking().CountAsync(d => d.Id == deviceId)).Should().Be(1);
    }
}
