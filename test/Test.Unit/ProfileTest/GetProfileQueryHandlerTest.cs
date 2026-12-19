using Application.Abstractions;
using Application.Contracts;
using Application.Features.Profile.Queries.Get;
using Domain.Aggregates;
using Domain.Common;
using FakeItEasy;
using FluentAssertions;

namespace Test.Unit.ProfileTest;

public class GetProfileQueryHandlerTest
{
    private readonly IProfileRepository _fakeRepo = A.Fake<IProfileRepository>();
    private readonly GetProfileQueryHandler _sut;

    public GetProfileQueryHandlerTest()
    {
        _sut = new GetProfileQueryHandler(_fakeRepo);
    }

    [Fact]
    public async Task Handle_Given_Profile_Should_Return_Ciphertext_And_Avatar()
    {
        var version = new string('a', 64);
        var ciphertext = new byte[] { 1, 2, 3 };
        var avatar = new byte[] { 4, 5 };
        A.CallTo(() => _fakeRepo.GetAsync(A<ISpecification<Profile>>._, A<CancellationToken>._))
            .Returns(new Profile(Guid.NewGuid(), version, ciphertext, avatar));

        var result = await _sut.Handle(new GetProfileQuery(version), CancellationToken.None);

        result.RequiredValue.Ciphertext.Should().Equal(ciphertext);
        result.RequiredValue.Avatar.Should().Equal(avatar);
    }

    [Fact]
    public async Task Handle_Given_No_Profile_Should_Return_NotFound()
    {
        A.CallTo(() => _fakeRepo.GetAsync(A<ISpecification<Profile>>._, A<CancellationToken>._))
            .Returns((Profile?)null);

        var result = await _sut.Handle(new GetProfileQuery(new string('a', 64)), CancellationToken.None);

        result.Error!.Type.Should().Be(ErrorType.NotFound);
    }
}
