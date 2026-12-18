using System.Reflection;
using Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration, Assembly assembly)
    {
        services.ConfigureSettings(configuration);
        services.AddJobs(configuration, assembly);
        services.AddPersistence(configuration, assembly);
        services.AddMassTransitRabbitMq();
        services.AddServices();
    }

    private static void ConfigureSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RabbitMqSettings>(configuration.GetSection("RabbitMq"));
    }

    private static void AddServices(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
    }
}
