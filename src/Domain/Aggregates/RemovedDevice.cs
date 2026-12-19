using Domain.Abstractions;

namespace Domain.Aggregates;

public sealed class RemovedDevice : AggregateRoot
{
    private RemovedDevice() : base(Guid.Empty) { }

    public RemovedDevice(Guid deviceId) : base(deviceId) { }
}
