using Application.Abstractions;
using Domain.Aggregates;

namespace Application.Contracts;

public interface IRemovedDeviceRepository : IRepository<RemovedDevice>
{
    Task<IReadOnlyList<RemovedDevice>> GetPurgeableAsync(DateTime now, CancellationToken cancellationToken = default);
}
