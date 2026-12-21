using Application.Abstractions;
using Application.Contracts;
using Application.Features.Store.Commands.Save;
using Domain.Common;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Test.Integration.Setup;

namespace Test.Integration.StoreTest;

public class SaveStoreCommandHandlerTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    private SaveStoreCommandHandler NewHandler()
    {
        var provider = Services.CreateScope().ServiceProvider;
        return new SaveStoreCommandHandler(provider.GetRequiredService<IAccountStoreRepository>(), provider.GetRequiredService<IRemovedDeviceRepository>(), provider.GetRequiredService<IUnitOfWork>());
    }

    private static SaveStoreCommand Command(Guid userId, int expectedVersion, int size = 16 * 1024) => new()
    {
        UserId = userId,
        DeviceId = Guid.NewGuid(),
        ExpectedVersion = expectedVersion,
        Ciphertext = new byte[size],
        RecoveryBox = new byte[32]
    };

    [Fact]
    public async Task Handle_First_Write_Should_Create_The_Store()
    {
        var userId = Guid.NewGuid();

        var result = await NewHandler().Handle(Command(userId, 0), CancellationToken.None);

        result.RequiredValue.Version.Should().Be(1);
        var stored = await Db.AccountStore.AsNoTracking().SingleAsync(s => s.Id == userId);
        stored.Version.Should().Be(1);
    }

    [Fact]
    public async Task Handle_Writes_In_Order_Should_Bump_The_Version_Each_Time()
    {
        var userId = Guid.NewGuid();

        await NewHandler().Handle(Command(userId, 0), CancellationToken.None);
        await NewHandler().Handle(Command(userId, 1, 32 * 1024), CancellationToken.None);
        var result = await NewHandler().Handle(Command(userId, 2, 64 * 1024), CancellationToken.None);

        result.RequiredValue.Version.Should().Be(3);
        var stored = await Db.AccountStore.AsNoTracking().SingleAsync(s => s.Id == userId);
        stored.Ciphertext.Should().HaveCount(64 * 1024);
    }

    [Fact]
    public async Task Handle_Given_Stale_Version_Should_Conflict_And_Keep_The_Stored_Blob()
    {
        var userId = Guid.NewGuid();
        await NewHandler().Handle(Command(userId, 0), CancellationToken.None);
        await NewHandler().Handle(Command(userId, 1, 32 * 1024), CancellationToken.None);

        var result = await NewHandler().Handle(Command(userId, 1, 64 * 1024), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Conflict);
        var stored = await Db.AccountStore.AsNoTracking().SingleAsync(s => s.Id == userId);
        stored.Version.Should().Be(2);
        stored.Ciphertext.Should().HaveCount(32 * 1024);
    }

    [Fact]
    public async Task Handle_Given_Two_First_Writes_At_Once_Should_Accept_One_And_Conflict_The_Other()
    {
        var userId = Guid.NewGuid();

        var results = await Task.WhenAll(
            NewHandler().Handle(Command(userId, 0), CancellationToken.None).AsTask(),
            NewHandler().Handle(Command(userId, 0, 32 * 1024), CancellationToken.None).AsTask());

        results.Count(r => r.Success).Should().Be(1);
        results.Single(r => !r.Success).Error!.Type.Should().Be(ErrorType.Conflict);
    }
}
