using MassTransit;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Quartz;
using Test.Integration.Setup.TestAuth;
using Testcontainers.PostgreSql;

namespace Test.Integration.Setup;

public class IntegrationTestFactory<TProgram, TDbContext> : WebApplicationFactory<TProgram>, IAsyncLifetime
    where TProgram : class where TDbContext : DbContext
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:latest")
        .WithCleanUp(true)
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<TDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<TDbContext>(options =>
            {
                options.UseNpgsql(_dbContainer.GetConnectionString(),
                    b => b.MigrationsAssembly(typeof(TDbContext).Assembly.FullName));
            });

            services.Configure<QuartzOptions>(options =>
                options["quartz.dataSource.default.connectionString"] = _dbContainer.GetConnectionString());

            var rmqDescriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IBusControl));

            if (rmqDescriptor is not null)
                services.Remove(rmqDescriptor);

            services.AddMassTransitTestHarness(cfg =>
            {
                cfg.AddConsumers(typeof(TProgram).Assembly);
            });

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "Test";
                    options.DefaultChallengeScheme = "Test";
                }).AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => { });

            services.AddAuthorizationBuilder()
                .AddPolicy("AdminOnly", policy => policy.RequireAssertion(_ => true))
                .AddPolicy("User", policy => policy.RequireAssertion(_ => true));
        });
    }

    public async virtual Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        var options = new DbContextOptionsBuilder<TDbContext>()
            .UseNpgsql(_dbContainer.GetConnectionString(),
                b => b.MigrationsAssembly(typeof(TDbContext).Assembly.FullName))
            .Options;

        await using var context = (TDbContext)Activator.CreateInstance(typeof(TDbContext), options)!;
        await context.Database.MigrateAsync();
    }

    public async virtual new Task DisposeAsync()
    {
        await _dbContainer.DisposeAsync();
    }
}
