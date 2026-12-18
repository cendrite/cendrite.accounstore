using Domain.Aggregates;
using Domain.Common;
using FluentAssertions;

namespace Test.Unit.DomainTest;

public class ProfileTest
{
    private static readonly string Version = new('a', Profile.VersionLength);
    private readonly Profile _sut = new(Guid.NewGuid());

    [Fact]
    public void Replace_Given_Valid_Values_Should_Store_Them()
    {
        var ciphertext = new byte[100];
        var avatar = new byte[1000];

        var result = _sut.Replace(Version, ciphertext, avatar);

        result.Success.Should().BeTrue();
        _sut.Version.Should().Be(Version);
        _sut.Ciphertext.Should().BeSameAs(ciphertext);
        _sut.Avatar.Should().BeSameAs(avatar);
    }

    [Fact]
    public void Replace_Without_Avatar_Should_Clear_It()
    {
        _sut.Replace(Version, new byte[100], new byte[1000]);

        var result = _sut.Replace(Version, new byte[100], null);

        result.Success.Should().BeTrue();
        _sut.Avatar.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    [InlineData("gggggggggggggggggggggggggggggggggggggggggggggggggggggggggggggggg")]
    public void Replace_Given_Invalid_Version_Should_Fail(string version)
    {
        _sut.Replace(version, new byte[100], null).Error!.Type.Should().Be(ErrorType.Validation);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(Profile.MaxCiphertextLength + 1)]
    public void Replace_Given_Invalid_Ciphertext_Size_Should_Fail(int size)
    {
        _sut.Replace(Version, new byte[size], null).Error!.Type.Should().Be(ErrorType.Validation);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(Profile.MaxAvatarLength + 1)]
    public void Replace_Given_Invalid_Avatar_Size_Should_Fail(int size)
    {
        _sut.Replace(Version, new byte[100], new byte[size]).Error!.Type.Should().Be(ErrorType.Validation);
    }
}
