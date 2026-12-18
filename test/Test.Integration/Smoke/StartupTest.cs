using FluentAssertions;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Test.Integration.Setup;

namespace Test.Integration.Smoke;

public class StartupTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    [Fact]
    public async Task Host_starts_with_migrated_database()
    {
        var applied = await Db.Database.GetAppliedMigrationsAsync();
        var response = await Client.GetAsync("/openapi/v1.json");

        applied.Should().HaveCount(2);
        (await Db.OutboxMessage.CountAsync()).Should().Be(0);
        response.IsSuccessStatusCode.Should().BeTrue();
    }
}
