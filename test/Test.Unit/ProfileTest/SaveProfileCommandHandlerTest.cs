using System.Security.Cryptography;
using Application.Abstractions;
using Application.Contracts;
using Application.Features.Profile.Commands.Save;
using Domain.Aggregates;
using Domain.Common;
using FakeItEasy;
using FluentAssertions;

namespace Test.Unit.ProfileTest;

public class SaveProfileCommandHandlerTest
{
    private readonly IProfileRepository _fakeRepo = A.Fake<IProfileRepository>();
    private readonly IRemovedDeviceRepository _fakeRemovedDeviceRepo = A.Fake<IRemovedDeviceRepository>();
    private readonly IUnitOfWork _fakeUow = A.Fake<IUnitOfWork>();
    private readonly SaveProfileCommandHandler _sut;

    public SaveProfileCommandHandlerTest()
    {
        _sut = new SaveProfileCommandHandler(_fakeRepo, _fakeRemovedDeviceRepo, _fakeUow);
        A.CallTo(() => _fakeRemovedDeviceRepo.GetByIdAsync(A<Guid>._, A<CancellationToken>._)).Returns((RemovedDevice?)null);
    }

    private static SaveProfileCommand Command(Guid userId, char version = 'a') => new()
    {
        UserId = userId,
        DeviceId = Guid.NewGuid(),
        Version = new string(version, 64),
        Ciphertext = new byte[100]
    };

    [Fact]
    public async Task Handle_Given_No_Profile_Should_Create_It()
    {
        var userId = Guid.NewGuid();
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns((Profile?)null);

        var result = await _sut.Handle(Command(userId), CancellationToken.None);

        result.Success.Should().BeTrue();
        A.CallTo(() => _fakeRepo.CreateAsync(A<Profile>.That.Matches(p => p.Id == userId && p.Version == new string('a', 64)), A<CancellationToken>._)).MustHaveHappenedOnceExactly();
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Handle_Given_Profile_Should_Replace_It()
    {
        var userId = Guid.NewGuid();
        var profile = new Profile(userId, new string('a', 64), new byte[100], new byte[10]);
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns(profile);

        var result = await _sut.Handle(Command(userId, 'b'), CancellationToken.None);

        result.Success.Should().BeTrue();
        profile.Version.Should().Be(new string('b', 64));
        profile.Avatar.Should().BeNull();
        profile.ContentTag.Should().Be(Convert.ToHexStringLower(SHA256.HashData(new byte[100])));
        A.CallTo(() => _fakeRepo.CreateAsync(A<Profile>._, A<CancellationToken>._)).MustNotHaveHappened();
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Handle_Given_Avatar_Should_Tag_The_Ciphertext_Followed_By_The_Avatar()
    {
        var userId = Guid.NewGuid();
        var profile = new Profile(userId, new string('a', 64), new byte[100], null);
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns(profile);

        await _sut.Handle(Command(userId) with { Ciphertext = [1, 2], Avatar = [3] }, CancellationToken.None);

        profile.ContentTag.Should().Be(Convert.ToHexStringLower(SHA256.HashData(new byte[] { 1, 2, 3 })));
    }

    [Fact]
    public async Task Handle_Given_Removed_Device_Should_Return_Unauthorized()
    {
        var command = Command(Guid.NewGuid());
        A.CallTo(() => _fakeRemovedDeviceRepo.GetByIdAsync(command.DeviceId, A<CancellationToken>._)).Returns(new RemovedDevice(command.DeviceId));

        var result = await _sut.Handle(command, CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Unauthorized);
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustNotHaveHappened();
    }
}
