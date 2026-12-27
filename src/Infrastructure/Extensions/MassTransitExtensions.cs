using System.Reflection;
using Infrastructure.Settings;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure.Extensions;

internal static class MassTransitExtensions
{
    internal static void AddMassTransitRabbitMq(this IServiceCollection services)
    {
        services.ConfigureMassTransit(Assembly.Load("Application"));
    }

    private static void ConfigureMassTransit(this IServiceCollection services,
        Assembly consumerAssembly, Action<IBusRegistrationConfigurator>? massTransitConfig = null,
        Action<IRabbitMqBusFactoryConfigurator, IBusRegistrationContext>? rabbitMqConfig = null)
    {
        services.AddMassTransit(x =>
        {
            massTransitConfig?.Invoke(x);

            x.SetEndpointNameFormatter(new DefaultEndpointNameFormatter("AccountStore-", false));
            x.AddConsumers(consumerAssembly);

            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitMqSettings = context.GetRequiredService<IOptions<RabbitMqSettings>>().Value;

                cfg.Host(rabbitMqSettings.Host, "/", h =>
                {
                    h.Username(rabbitMqSettings.Username ??
                               throw new InvalidOperationException("Cannot initialize RabbitMQ without a username"));
                    h.Password(rabbitMqSettings.Password ??
                               throw new InvalidOperationException("Cannot initialize RabbitMQ without a password"));
                });

                cfg.UseMessageRetry(r => r.Interval(5, TimeSpan.FromSeconds(5)));

                cfg.UseCircuitBreaker(cb =>
                {
                    cb.TrackingPeriod = TimeSpan.FromMinutes(1);
                    cb.TripThreshold = 15;
                    cb.ActiveThreshold = 10;
                    cb.ResetInterval = TimeSpan.FromMinutes(5);
                });

                rabbitMqConfig?.Invoke(cfg, context);
                cfg.ConfigureEndpoints(context);
            });
        });
    }
}
