using System.Net;
using System.Net.Http.Json;
using Application.Features.Store.Commands.Save;
using Application.Features.Store.Queries.Get;
using Domain.Aggregates;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Test.Integration.Setup;
using Test.Integration.Setup.TestAuth;

namespace Test.Integration.EndpointTest;

public class StoreEndpointsTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    private Task<HttpResponseMessage> Post(int expectedVersion, int size) =>
        Client.PostAsJsonAsync("api/store", new { ExpectedVersion = expectedVersion, Ciphertext = new byte[size], RecoveryBox = new byte[32] });

    [Fact]
    public async Task Post_First_Write_Should_Store_It_For_The_Caller()
    {
        var response = await Post(0, 16 * 1024);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<SaveStoreDto>())!.Version.Should().Be(1);
        var stored = await Db.AccountStore.AsNoTracking().SingleAsync(s => s.Id == TestAuthHandler.UserId);
        stored.Ciphertext.Should().HaveCount(16 * 1024);
    }

    [Fact]
    public async Task Post_Given_Stale_Version_Should_Return_Conflict()
    {
        await Post(0, 16 * 1024);

        var response = await Post(0, 32 * 1024);

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Post_Given_Size_Not_Allowed_Should_Return_BadRequest()
    {
        var response = await Post(0, 100);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_Should_Return_The_Callers_Latest_Store()
    {
        await Post(0, 16 * 1024);
        await Post(1, 32 * 1024);

        var response = await Client.GetAsync("api/store");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var store = (await response.Content.ReadFromJsonAsync<GetStoreDto>())!;
        store.Version.Should().Be(2);
        store.Ciphertext.Should().HaveCount(32 * 1024);
    }

    [Fact]
    public async Task Get_Given_No_Store_Should_Return_NotFound()
    {
        var response = await Client.GetAsync("api/store");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_Given_Removed_Device_Should_Return_Unauthorized()
    {
        await Post(0, 16 * 1024);
        Db.RemovedDevice.Add(new RemovedDevice(TestAuthHandler.DeviceId));
        await Db.SaveChangesAsync();

        var response = await Client.GetAsync("api/store");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Post_Given_Removed_Device_Should_Return_Unauthorized()
    {
        Db.RemovedDevice.Add(new RemovedDevice(TestAuthHandler.DeviceId));
        await Db.SaveChangesAsync();

        var response = await Post(0, 16 * 1024);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await Db.AccountStore.AsNoTracking().AnyAsync()).Should().BeFalse();
    }
}
