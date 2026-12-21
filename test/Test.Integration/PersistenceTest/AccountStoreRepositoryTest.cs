using Application.Abstractions;
using Application.Contracts;
using Application.Exceptions;
using Domain.Aggregates;
using FluentAssertions;
using Infrastructure.Persistence.Context;
using Microsoft.Extensions.DependencyInjection;
using Test.Integration.Setup;

namespace Test.Integration.PersistenceTest;

public class AccountStoreRepositoryTest(IntegrationTestFactory<Program, AccountStoreDbContext> factory) : IntegrationTestBase(factory)
{
    private (IAccountStoreRepository Repository, IUnitOfWork UnitOfWork) NewScope()
    {
        var provider = Services.CreateScope().ServiceProvider;
        return (provider.GetRequiredService<IAccountStoreRepository>(), provider.GetRequiredService<IUnitOfWork>());
    }

    [Fact]
    public async Task Create_Should_Persist_The_Store()
    {
        var userId = Guid.NewGuid();
        var ciphertext = Enumerable.Range(0, 16 * 1024).Select(i => (byte)i).ToArray();
        var writer = NewScope();

        await writer.Repository.CreateAsync(new AccountStore(userId, ciphertext, new byte[32]));
        await writer.UnitOfWork.SaveChangesAsync();

        var stored = await NewScope().Repository.GetByIdAsync(userId);
        stored!.Version.Should().Be(1);
        stored.Ciphertext.Should().Equal(ciphertext);
        stored.Created.Should().NotBe(default);
    }

    [Fact]
    public async Task Replace_Should_Persist_The_New_Version()
    {
        var userId = Guid.NewGuid();
        var writer = NewScope();
        await writer.Repository.CreateAsync(new AccountStore(userId, new byte[16 * 1024], new byte[32]));
        await writer.UnitOfWork.SaveChangesAsync();

        var updater = NewScope();
        var store = await updater.Repository.GetByIdAsync(userId);
        store!.Replace(1, new byte[32 * 1024], new byte[32]);
        await updater.UnitOfWork.SaveChangesAsync();

        var stored = await NewScope().Repository.GetByIdAsync(userId);
        stored!.Version.Should().Be(2);
        stored.Ciphertext.Should().HaveCount(32 * 1024);
    }

    [Fact]
    public async Task Save_Given_Two_Writers_On_The_Same_Version_Should_Reject_The_Second()
    {
        var userId = Guid.NewGuid();
        var writer = NewScope();
        await writer.Repository.CreateAsync(new AccountStore(userId, new byte[16 * 1024], new byte[32]));
        await writer.UnitOfWork.SaveChangesAsync();

        var first = NewScope();
        var second = NewScope();
        var firstStore = await first.Repository.GetByIdAsync(userId);
        var secondStore = await second.Repository.GetByIdAsync(userId);
        firstStore!.Replace(1, new byte[32 * 1024], new byte[32]);
        secondStore!.Replace(1, new byte[64 * 1024], new byte[32]);

        await first.UnitOfWork.SaveChangesAsync();
        var act = () => second.UnitOfWork.SaveChangesAsync();

        await act.Should().ThrowAsync<ConcurrencyConflictException>();
        var stored = await NewScope().Repository.GetByIdAsync(userId);
        stored!.Version.Should().Be(2);
        stored.Ciphertext.Should().HaveCount(32 * 1024);
    }

    [Fact]
    public async Task Save_Given_Two_Creates_For_The_Same_User_Should_Reject_The_Second()
    {
        var userId = Guid.NewGuid();
        var first = NewScope();
        var second = NewScope();
        await first.Repository.CreateAsync(new AccountStore(userId, new byte[16 * 1024], new byte[32]));
        await second.Repository.CreateAsync(new AccountStore(userId, new byte[32 * 1024], new byte[32]));

        await first.UnitOfWork.SaveChangesAsync();
        var act = () => second.UnitOfWork.SaveChangesAsync();

        await act.Should().ThrowAsync<ConcurrencyConflictException>();
    }
}
