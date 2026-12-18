using Application.Abstractions;
using Application.Contracts;
using Domain.Aggregates;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class AccountStoreRepository(AccountStoreDbContext context) : IAccountStoreRepository
{
    public async Task<AccountStore> CreateAsync(AccountStore entity, CancellationToken cancellationToken = default)
    {
        var entry = await context.AccountStore.AddAsync(entity, cancellationToken);
        return entry.Entity;
    }

    public async Task<AccountStore?> GetByIdAsync(Guid tenantId, CancellationToken cancellationToken = default)
    {
        return await context.AccountStore.FirstOrDefaultAsync(x => x.Id == tenantId, cancellationToken);
    }

    public async Task<AccountStore?> GetAsync(ISpecification<AccountStore> spec, CancellationToken cancellationToken = default)
    {
        var query = context.AccountStore.Where(spec.Criteria);

        query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public Task DeleteAsync(AccountStore entity, CancellationToken cancellationToken = default)
    {
        context.AccountStore.Remove(entity);
        return Task.CompletedTask;
    }
}
