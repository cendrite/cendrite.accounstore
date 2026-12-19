using Domain.Abstractions;

namespace Domain.Aggregates;

public sealed class RemovedDevice : AggregateRoot
{
    public static readonly TimeSpan RetentionPeriod = TimeSpan.FromMinutes(30);

    private RemovedDevice() : base(Guid.Empty) { }

    public RemovedDevice(Guid deviceId) : base(deviceId) { }
}
