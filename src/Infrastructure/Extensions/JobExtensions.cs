using System.Reflection;
using Infrastructure.Jobs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Infrastructure.Extensions;

internal static class JobExtensions
{
    internal static void AddJobs(this IServiceCollection services, IConfiguration configuration, Assembly assembly)
    {
        services.AddQuartz(configure =>
        {
            configure.SchedulerId = "AUTO";

            var outboxJobKey = new JobKey($"{nameof(ProcessOutboxMessageJob)}-{assembly.GetName()}");

            configure.AddJob<ProcessOutboxMessageJob>(outboxJobKey)
                .AddTrigger(trigger => trigger.ForJob(outboxJobKey)
                    .WithSimpleSchedule(schedule => schedule.WithIntervalInSeconds(10).RepeatForever()));

            var purgeRemovedDevicesJobKey = new JobKey($"{nameof(PurgeRemovedDevicesJob)}-{assembly.GetName()}");

            configure.AddJob<PurgeRemovedDevicesJob>(purgeRemovedDevicesJobKey)
                .AddTrigger(trigger => trigger.ForJob(purgeRemovedDevicesJobKey)
                    .WithCronSchedule("0 0 1 * * ?"));

            configure.UsePersistentStore(store =>
            {
                store.UsePostgres(options =>
                {
                    options.ConnectionString = configuration.GetConnectionString(PersistenceExtensions.ConnectionStringName)
                        ?? throw new InvalidOperationException($"Missing {PersistenceExtensions.ConnectionStringName} connection string.");
                });

                store.UseSystemTextJsonSerializer();
                store.UseClustering();
            });
        });

        services.AddQuartzHostedService();
    }
}
