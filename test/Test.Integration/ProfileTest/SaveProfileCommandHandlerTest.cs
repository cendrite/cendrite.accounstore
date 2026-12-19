using Application.Abstractions;
using Application.Contracts;
using Application.Features.Profile.Commands.Save;
using Domain.Common;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Test.Integration.Setup;

namespace Test.Integration.ProfileTest;

public class SaveProfileCommandHandlerTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    private SaveProfileCommandHandler NewHandler()
    {
        var provider = Services.CreateScope().ServiceProvider;
        return new SaveProfileCommandHandler(provider.GetRequiredService<IProfileRepository>(), provider.GetRequiredService<IUnitOfWork>());
    }

    private static SaveProfileCommand Command(Guid userId, char version, int? avatar = null) => new()
    {
        UserId = userId,
        Version = new string(version, 64),
        Ciphertext = new byte[100],
        Avatar = avatar is null ? null : new byte[avatar.Value]
    };

    [Fact]
    public async Task Handle_First_Write_Should_Create_The_Profile()
    {
        var userId = Guid.NewGuid();

        var result = await NewHandler().Handle(Command(userId, 'a', 1024), CancellationToken.None);

        result.Success.Should().BeTrue();
        var stored = await Db.Profile.AsNoTracking().SingleAsync(p => p.Id == userId);
        stored.Version.Should().Be(new string('a', 64));
        stored.Avatar.Should().HaveCount(1024);
    }

    [Fact]
    public async Task Handle_Second_Write_Should_Replace_The_Profile_And_Clear_The_Avatar()
    {
        var userId = Guid.NewGuid();
        await NewHandler().Handle(Command(userId, 'a', 1024), CancellationToken.None);

        var result = await NewHandler().Handle(Command(userId, 'b'), CancellationToken.None);

        result.Success.Should().BeTrue();
        var stored = await Db.Profile.AsNoTracking().SingleAsync(p => p.Id == userId);
        stored.Version.Should().Be(new string('b', 64));
        stored.Avatar.Should().BeNull();
    }

    [Fact]
    public async Task Handle_Same_Write_Twice_Should_Succeed()
    {
        var userId = Guid.NewGuid();
        await NewHandler().Handle(Command(userId, 'a'), CancellationToken.None);

        var result = await NewHandler().Handle(Command(userId, 'a'), CancellationToken.None);

        result.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_Given_Version_Of_Another_User_Should_Conflict()
    {
        await NewHandler().Handle(Command(Guid.NewGuid(), 'a'), CancellationToken.None);

        var result = await NewHandler().Handle(Command(Guid.NewGuid(), 'a'), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Conflict);
    }
}
