using System.Net;
using System.Net.Http.Json;
using Application.Features.Store.Commands.Save;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Test.Integration.Setup;
using Test.Integration.Setup.TestAuth;

namespace Test.Integration.EndpointTest;

public class StoreEndpointsTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    private Task<HttpResponseMessage> Post(int expectedVersion, int size) =>
        Client.PostAsJsonAsync("api/store", new { ExpectedVersion = expectedVersion, Ciphertext = new byte[size] });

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
}
