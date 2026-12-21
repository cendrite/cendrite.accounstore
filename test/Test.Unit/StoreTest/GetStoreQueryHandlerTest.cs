using Application.Contracts;
using Application.Features.Store.Queries.Get;
using Domain.Aggregates;
using Domain.Common;
using FakeItEasy;
using FluentAssertions;

namespace Test.Unit.StoreTest;

public class GetStoreQueryHandlerTest
{
    private readonly IAccountStoreRepository _fakeRepo = A.Fake<IAccountStoreRepository>();
    private readonly IRemovedDeviceRepository _fakeRemovedDeviceRepo = A.Fake<IRemovedDeviceRepository>();
    private readonly GetStoreQueryHandler _sut;

    public GetStoreQueryHandlerTest()
    {
        _sut = new GetStoreQueryHandler(_fakeRepo, _fakeRemovedDeviceRepo);
        A.CallTo(() => _fakeRemovedDeviceRepo.GetByIdAsync(A<Guid>._, A<CancellationToken>._)).Returns((RemovedDevice?)null);
    }

    [Fact]
    public async Task Handle_Given_Store_Should_Return_Version_And_Ciphertext()
    {
        var userId = Guid.NewGuid();
        var ciphertext = new byte[16 * 1024];
        ciphertext[0] = 7;
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns(new AccountStore(userId, ciphertext, new byte[32]));

        var result = await _sut.Handle(new GetStoreQuery(userId, Guid.NewGuid()), CancellationToken.None);

        result.RequiredValue.Version.Should().Be(1);
        result.RequiredValue.Ciphertext.Should().Equal(ciphertext);
    }

    [Fact]
    public async Task Handle_Given_No_Store_Should_Return_NotFound()
    {
        var userId = Guid.NewGuid();
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns((AccountStore?)null);

        var result = await _sut.Handle(new GetStoreQuery(userId, Guid.NewGuid()), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public async Task Handle_Given_Removed_Device_Should_Return_Unauthorized()
    {
        var deviceId = Guid.NewGuid();
        A.CallTo(() => _fakeRemovedDeviceRepo.GetByIdAsync(deviceId, A<CancellationToken>._)).Returns(new RemovedDevice(deviceId));

        var result = await _sut.Handle(new GetStoreQuery(Guid.NewGuid(), deviceId), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Unauthorized);
        A.CallTo(() => _fakeRepo.GetByIdAsync(A<Guid>._, A<CancellationToken>._)).MustNotHaveHappened();
    }
}
