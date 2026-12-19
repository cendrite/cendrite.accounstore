using Application.Abstractions;
using Application.Contracts;
using Domain.Aggregates;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class RemovedDeviceRepository(AccountStoreDbContext context) : IRemovedDeviceRepository
{
    public async Task<RemovedDevice> CreateAsync(RemovedDevice entity, CancellationToken cancellationToken = default)
    {
        var entry = await context.RemovedDevice.AddAsync(entity, cancellationToken);
        return entry.Entity;
    }

    public async Task<RemovedDevice?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await context.RemovedDevice.FirstOrDefaultAsync(x => x.Id == tenantId, cancellationToken);
    }

    public async Task<RemovedDevice?> GetAsync(ISpecification<RemovedDevice> spec, CancellationToken cancellationToken = default)
    {
        var query = context.RemovedDevice.Where(spec.Criteria);

        query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RemovedDevice>> GetPurgeableAsync(DateTime now, CancellationToken cancellationToken = default)
    {
        var cutoff = now - RemovedDevice.RetentionPeriod;
        return await context.RemovedDevice
            .Where(d => d.Created <= cutoff)
            .ToListAsync(cancellationToken);
    }

    public Task DeleteAsync(RemovedDevice entity, CancellationToken cancellationToken = default)
    {
        context.RemovedDevice.Remove(entity);
        return Task.CompletedTask;
    }
}
