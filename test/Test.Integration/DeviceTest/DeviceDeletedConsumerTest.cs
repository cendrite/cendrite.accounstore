using Application.Features.Device.Consumers;
using Cendrite.Message.Contracts.Messages.Device;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Test.Integration.Setup;

namespace Test.Integration.DeviceTest;

public class DeviceDeletedConsumerTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task Consume_Should_Record_The_Removed_Device_Once()
    {
        var deviceId = Guid.NewGuid();
        var consumer = Harness.GetConsumerHarness<DeviceDeletedConsumer>();

        var first = new DeviceDeletedMessage { CorrelationId = Guid.NewGuid(), DeviceId = deviceId };
        var second = new DeviceDeletedMessage { CorrelationId = Guid.NewGuid(), DeviceId = deviceId };

        await Harness.Bus.Publish(first);
        (await consumer.Consumed.Any<DeviceDeletedMessage>(m => m.Context.Message.CorrelationId == first.CorrelationId)).Should().BeTrue();
        await Harness.Bus.Publish(second);
        (await consumer.Consumed.Any<DeviceDeletedMessage>(m => m.Context.Message.CorrelationId == second.CorrelationId)).Should().BeTrue();

        (await Db.RemovedDevice.AsNoTracking().CountAsync(d => d.Id == deviceId)).Should().Be(1);
    }
}
