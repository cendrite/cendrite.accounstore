using AutoFixture;
using Infrastructure.Persistence.Context;
using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Test.Integration.Setup;

[Collection("AccountStoreApplication")]
public class IntegrationTestBase : IAsyncLifetime
{
    protected readonly IServiceProvider Services;
    protected readonly AccountStoreDbContext Db;
    protected readonly HttpClient Client;
    protected readonly ITestHarness Harness;
    protected readonly Fixture Fixture = new();

    public IntegrationTestBase(IntegrationTestFactory<Program, AccountStoreDbContext> factory)
    {
        Services = factory.Services;
        Harness = factory.Services.GetTestHarness();
        var scope = factory.Services.CreateScope();
        Db = scope.ServiceProvider.GetRequiredService<AccountStoreDbContext>();
        Client = factory.CreateClient();
    }

    public Task InitializeAsync() => Harness.Start();

    public async Task DisposeAsync()
    {
        await Db.AccountStore.ExecuteDeleteAsync();
        await Db.Profile.ExecuteDeleteAsync();
        await Db.RemovedDevice.ExecuteDeleteAsync();
        await Db.OutboxMessage.ExecuteDeleteAsync();
        await Harness.Stop();
    }
}
