using System.Reflection;
using Application.Abstractions;
using Application.Contracts;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

internal static class PersistenceExtensions
{
    internal const string ConnectionStringName = "AccountStoreDbConnectionString";

    internal static void AddPersistence(this IServiceCollection services, IConfiguration configuration, Assembly assembly)
    {
        services.AddDbContext<AccountStoreDbContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString(ConnectionStringName),
                contextOptionsBuilder =>
                {
                    contextOptionsBuilder.MigrationsAssembly(assembly.FullName);
                    contextOptionsBuilder.EnableRetryOnFailure();
                });
        });

        services.AddRepositories();
    }

    private static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();
        services.AddScoped<IAccountStoreRepository, AccountStoreRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<IRemovedDeviceRepository, RemovedDeviceRepository>();
    }
}
