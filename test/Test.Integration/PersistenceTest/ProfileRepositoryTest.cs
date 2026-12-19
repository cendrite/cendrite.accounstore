using Application.Abstractions;
using Application.Contracts;
using Application.Exceptions;
using Domain.Aggregates;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using Microsoft.Extensions.DependencyInjection;
using Test.Integration.Setup;

namespace Test.Integration.PersistenceTest;

public class ProfileRepositoryTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    private static string NewVersion() => Convert.ToHexStringLower(Guid.NewGuid().ToByteArray()) + Convert.ToHexStringLower(Guid.NewGuid().ToByteArray());

    private (IProfileRepository Repository, IUnitOfWork UnitOfWork) NewScope()
    {
        var provider = Services.CreateScope().ServiceProvider;
        return (provider.GetRequiredService<IProfileRepository>(), provider.GetRequiredService<IUnitOfWork>());
    }

    [Fact]
    public async Task Create_Should_Persist_The_Profile()
    {
        var userId = Guid.NewGuid();
        var version = NewVersion();
        var writer = NewScope();

        await writer.Repository.CreateAsync(new Profile(userId, version, [1, 2, 3], [4, 5]));
        await writer.UnitOfWork.SaveChangesAsync();

        var stored = await NewScope().Repository.GetByIdAsync(userId);
        stored!.Version.Should().Be(version);
        stored.Ciphertext.Should().Equal(1, 2, 3);
        stored.Avatar.Should().Equal(4, 5);
    }

    [Fact]
    public async Task Create_Without_Avatar_Should_Persist_Null()
    {
        var userId = Guid.NewGuid();
        var writer = NewScope();

        await writer.Repository.CreateAsync(new Profile(userId, NewVersion(), [1], null));
        await writer.UnitOfWork.SaveChangesAsync();

        var stored = await NewScope().Repository.GetByIdAsync(userId);
        stored!.Avatar.Should().BeNull();
    }

    [Fact]
    public async Task Save_Given_A_Version_Already_In_Use_Should_Reject_It()
    {
        var version = NewVersion();
        var first = NewScope();
        await first.Repository.CreateAsync(new Profile(Guid.NewGuid(), version, [1], null));
        await first.UnitOfWork.SaveChangesAsync();

        var second = NewScope();
        await second.Repository.CreateAsync(new Profile(Guid.NewGuid(), version, [2], null));
        var act = () => second.UnitOfWork.SaveChangesAsync();

        await act.Should().ThrowAsync<ConcurrencyConflictException>();
    }
}
