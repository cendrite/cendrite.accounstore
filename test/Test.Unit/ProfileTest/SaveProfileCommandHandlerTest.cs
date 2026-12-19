using Application.Abstractions;
using Application.Contracts;
using Application.Exceptions;
using Application.Features.Profile.Commands.Save;
using Domain.Aggregates;
using Domain.Common;
using FakeItEasy;
using FluentAssertions;

namespace Test.Unit.ProfileTest;

public class SaveProfileCommandHandlerTest
{
    private readonly IProfileRepository _fakeRepo = A.Fake<IProfileRepository>();
    private readonly IUnitOfWork _fakeUow = A.Fake<IUnitOfWork>();
    private readonly SaveProfileCommandHandler _sut;

    public SaveProfileCommandHandlerTest()
    {
        _sut = new SaveProfileCommandHandler(_fakeRepo, _fakeUow);
    }

    private static SaveProfileCommand Command(Guid userId, char version = 'a') => new()
    {
        UserId = userId,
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
        A.CallTo(() => _fakeRepo.CreateAsync(A<Profile>._, A<CancellationToken>._)).MustNotHaveHappened();
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task Handle_Given_Conflicting_Write_Should_Conflict()
    {
        var userId = Guid.NewGuid();
        A.CallTo(() => _fakeRepo.GetByIdAsync(userId, A<CancellationToken>._)).Returns((Profile?)null);
        A.CallTo(() => _fakeUow.SaveChangesAsync(A<CancellationToken>._)).Throws(new ConcurrencyConflictException("conflict", new Exception()));

        var result = await _sut.Handle(Command(userId), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.Conflict);
    }
}
