using Application.Abstractions;
using Application.Contracts;
using Domain.Aggregates;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class ProfileRepository(AccountStoreDbContext context) : IProfileRepository
{
    public async Task<Profile> CreateAsync(Profile entity, CancellationToken cancellationToken = default)
    {
        var entry = await context.Profile.AddAsync(entity, cancellationToken);
        return entry.Entity;
    }

    public async Task<Profile?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await context.Profile.FirstOrDefaultAsync(x => x.Id == tenantId, cancellationToken);
    }

    public async Task<Profile?> GetAsync(ISpecification<Profile> spec, CancellationToken cancellationToken = default)
    {
        var query = context.Profile.Where(spec.Criteria);

        query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<string?> GetContentTagAsync(ISpecification<Profile> spec, CancellationToken cancellationToken = default)
    {
        return await context.Profile.Where(spec.Criteria).Select(p => p.ContentTag).FirstOrDefaultAsync(cancellationToken);
    }

    public Task DeleteAsync(Profile entity, CancellationToken cancellationToken = default)
    {
        context.Profile.Remove(entity);
        return Task.CompletedTask;
    }
}
