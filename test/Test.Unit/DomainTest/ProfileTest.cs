using System.Security.Cryptography;
using Domain.Aggregates;
using Domain.Common;
using FluentAssertions;

namespace Test.Unit.DomainTest;

public class ProfileTest
{
    private static readonly string Version = new('a', Profile.VersionLength);
    private readonly Profile _sut = new(Guid.NewGuid(), Version, new byte[10], null);

    [Fact]
    public void Constructor_Should_Store_The_Values()
    {
        var userId = Guid.NewGuid();
        var ciphertext = new byte[100];
        var avatar = new byte[1000];

        var profile = new Profile(userId, Version, ciphertext, avatar);

        profile.Id.Should().Be(userId);
        profile.Version.Should().Be(Version);
        profile.Ciphertext.Should().BeSameAs(ciphertext);
        profile.Avatar.Should().BeSameAs(avatar);
    }

    [Fact]
    public void Constructor_Given_Invalid_Version_Should_Throw()
    {
        var act = () => new Profile(Guid.NewGuid(), "abc", new byte[100], null);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Replace_Given_Valid_Values_Should_Store_Them()
    {
        var newVersion = new string('b', Profile.VersionLength);
        var ciphertext = new byte[100];
        var avatar = new byte[1000];

        var result = _sut.Replace(newVersion, ciphertext, avatar);

        result.Success.Should().BeTrue();
        _sut.Version.Should().Be(newVersion);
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

    [Fact]
    public void Replace_Should_Tag_The_Ciphertext_Followed_By_The_Avatar()
    {
        var ciphertext = new byte[] { 1, 2, 3 };
        var avatar = new byte[] { 4, 5 };

        _sut.Replace(Version, ciphertext, avatar);

        _sut.ContentTag.Should().Be(Convert.ToHexStringLower(SHA256.HashData(new byte[] { 1, 2, 3, 4, 5 })));
    }

    [Fact]
    public void Replace_Without_Avatar_Should_Tag_The_Ciphertext()
    {
        var ciphertext = new byte[] { 1, 2, 3 };

        _sut.Replace(Version, ciphertext, null);

        _sut.ContentTag.Should().Be(Convert.ToHexStringLower(SHA256.HashData(ciphertext)));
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
