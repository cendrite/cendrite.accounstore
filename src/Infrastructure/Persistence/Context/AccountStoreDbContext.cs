using Domain.Aggregates;
using Infrastructure.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Context;

public class AccountStoreDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<AccountStore> AccountStore { get; init; }
    public DbSet<Profile> Profile { get; init; }
    public DbSet<RemovedDevice> RemovedDevice { get; init; }
    public DbSet<OutboxMessage> OutboxMessage { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountStoreDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
