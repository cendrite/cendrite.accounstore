using Application.Abstractions;
using Application.Contracts;
using Application.Exceptions;
using Application.Features.Store.Commands.Save;
using Domain.Aggregates;
using Domain.Common;
using FakeItEasy;
using FluentAssertions;

namespace Test.Unit.StoreTest;

public class SaveStoreCommandHandlerTest
{
    private readonly IAccountStoreRepository _fakeRepo = A.Fake<IAccountStoreRepository>();
    private readonly IRemovedDeviceRepository _fakeRemovedDeviceRepo = A.Fake<IRemovedDeviceRepository>();
    private readonly IUnitOfWork _fakeUow = A.Fake<IUnitOfWork>();
    private readonly SaveStoreCommandHandler _sut;

    public SaveStoreCommandHandlerTest()
    {
        _sut = new SaveStoreCommandHandler(_fakeRepo, _fakeRemovedDeviceRepo, _fakeUow);
        A.CallTo(() => _fakeRemovedDeviceRepo.GetByIdAsync(A<Guid>._, A<CancellationToken>._)).Returns((RemovedDevice?)null);
        A.CallTo(() => _fakeRepo.CreateAsync(A<AccountStore>._, A<CancellationToken>._)).ReturnsLazily((AccountStore s, CancellationToken _) => s);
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
    public async Task Handle_Given_No_Store_And_Version_Zero_Should_Create_It()
    {
        var userId = Guid.NewGuid();
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns((AccountStore?)null);

        var result = await _sut.Handle(Command(userId, 0), CancellationToken.None);

        result.RequiredValue.Version.Should().Be(1);
        A.CallTo(() => _fakeRepo.CreateAsync(A<AccountStore>.That.Matches(s => s.Id == userId), A<CancellationToken>._)).MustHaveHappenedOnceExactly();
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Handle_Given_No_Store_And_Version_Above_Zero_Should_Conflict()
    {
        var userId = Guid.NewGuid();
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns((AccountStore?)null);

        var result = await _sut.Handle(Command(userId, 3), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Conflict);
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task Handle_Given_Current_Version_Should_Replace_And_Return_New_Version()
    {
        var userId = Guid.NewGuid();
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns(new AccountStore(userId, new byte[16 * 1024], new byte[32]));

        var result = await _sut.Handle(Command(userId, 1, 32 * 1024), CancellationToken.None);

        result.RequiredValue.Version.Should().Be(2);
        A.CallTo(() => _fakeRepo.CreateAsync(A<AccountStore>._, A<CancellationToken>._)).MustNotHaveHappened();
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Handle_Given_Stale_Version_Should_Conflict()
    {
        var userId = Guid.NewGuid();
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns(new AccountStore(userId, new byte[16 * 1024], new byte[32]));

        var result = await _sut.Handle(Command(userId, 0), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Conflict);
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task Handle_Given_Concurrent_Write_Should_Conflict()
    {
        var userId = Guid.NewGuid();
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns(new AccountStore(userId, new byte[16 * 1024], new byte[32]));
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).Throws(new ConcurrencyConflictException("conflict", new Exception()));

        var result = await _sut.Handle(Command(userId, 1), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Conflict);
    }

    [Fact]
    public async Task Handle_Given_Removed_Device_Should_Return_Unauthorized()
    {
        var command = Command(Guid.NewGuid(), 0);
        A.CallTo(() => _fakeRemovedDeviceRepo.GetByIdAsync(command.DeviceId, A<CancellationToken>._)).Returns(new RemovedDevice(command.DeviceId));

        var result = await _sut.Handle(command, CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Unauthorized);
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustNotHaveHappened();
    }
}
