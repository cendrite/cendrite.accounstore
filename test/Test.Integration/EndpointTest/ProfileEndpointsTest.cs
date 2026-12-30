using System.Net;
using System.Net.Http.Json;
using Application.Features.Profile.Queries.Get;
using Domain.Aggregates;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Test.Integration.Setup;
using Test.Integration.Setup.TestAuth;

namespace Test.Integration.EndpointTest;

public class ProfileEndpointsTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    private Task<HttpResponseMessage> Post(string version, int ciphertext = 100, int? avatar = null) =>
        Client.PostAsJsonAsync("api/profile", new
        {
            Version = version,
            Ciphertext = new byte[ciphertext],
            Avatar = avatar is null ? null : new byte[avatar.Value]
        });

    [Fact]
    public async Task Post_Should_Store_The_Profile_For_The_Caller()
    {
        var response = await Post(new string('a', 64), avatar: 1024);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var stored = await Db.Profile.AsNoTracking().SingleAsync(p => p.Id == TestAuthHandler.UserId);
        stored.Version.Should().Be(new string('a', 64));
        stored.Avatar.Should().HaveCount(1024);
    }

    [Fact]
    public async Task Post_Given_Invalid_Version_Should_Return_BadRequest()
    {
        var response = await Post("abc");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Get_Should_Return_The_Profile_With_That_Version()
    {
        await Post(new string('b', 64), ciphertext: 200, avatar: 1024);

        var response = await Client.GetAsync($"api/profile/{new string('b', 64)}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var profile = (await response.Content.ReadFromJsonAsync<ProfileContentDto>())!;
        profile.Ciphertext.Should().HaveCount(200);
        profile.Avatar.Should().HaveCount(1024);
    }

    [Fact]
    public async Task Get_Should_Return_The_Content_Tag_As_ETag()
    {
        await Post(new string('b', 64), avatar: 1024);
        var stored = await Db.Profile.AsNoTracking().SingleAsync(p => p.Id == TestAuthHandler.UserId);

        var response = await Client.GetAsync($"api/profile/{new string('b', 64)}");

        response.Headers.ETag!.Tag.Should().Be($"\"{stored.ContentTag}\"");
    }

    [Fact]
    public async Task Get_Given_Current_ETag_Should_Return_NotModified()
    {
        await Post(new string('b', 64), avatar: 1024);
        var etag = (await Client.GetAsync($"api/profile/{new string('b', 64)}")).Headers.ETag!.Tag;
        var request = new HttpRequestMessage(HttpMethod.Get, $"api/profile/{new string('b', 64)}");
        request.Headers.IfNoneMatch.ParseAdd(etag);

        var response = await Client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.NotModified);
        response.Headers.ETag!.Tag.Should().Be(etag);
        (await response.Content.ReadAsByteArrayAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task Get_Given_Stale_ETag_Should_Return_The_Profile()
    {
        await Post(new string('b', 64), ciphertext: 200, avatar: 1024);
        var request = new HttpRequestMessage(HttpMethod.Get, $"api/profile/{new string('b', 64)}");
        request.Headers.IfNoneMatch.ParseAdd($"\"{new string('0', 64)}\"");

        var response = await Client.SendAsync(request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var profile = (await response.Content.ReadFromJsonAsync<ProfileContentDto>())!;
        profile.Ciphertext.Should().HaveCount(200);
        profile.Avatar.Should().HaveCount(1024);
    }

    [Fact]
    public async Task Get_Given_Unknown_Version_Should_Return_NotFound()
    {
        var response = await Client.GetAsync($"api/profile/{new string('c', 64)}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Post_Given_Removed_Device_Should_Return_Unauthorized()
    {
        Db.RemovedDevice.Add(new RemovedDevice(TestAuthHandler.DeviceId));
        await Db.SaveChangesAsync();

        var response = await Post(new string('d', 64));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await Db.Profile.AsNoTracking().AnyAsync()).Should().BeFalse();
    }
}
