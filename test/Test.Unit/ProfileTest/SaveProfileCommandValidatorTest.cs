using Application.Features.Profile.Commands.Save;
using FluentAssertions;

namespace Test.Unit.ProfileTest;

public class SaveProfileCommandValidatorTest
{
    private readonly SaveProfileCommandValidator _sut = new();

    private static SaveProfileCommand Command(string? version = null, int ciphertext = 100, int? avatar = null) => new()
    {
        UserId = Guid.NewGuid(),
        DeviceId = Guid.NewGuid(),
        Version = version ?? new string('a', 64),
        Ciphertext = new byte[ciphertext],
        Avatar = avatar is null ? null : new byte[avatar.Value]
    };

    [Fact]
    public void Validate_Given_Valid_Command_Should_Pass()
    {
        _sut.Validate(Command(avatar: 1024)).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Without_Avatar_Should_Pass()
    {
        _sut.Validate(Command()).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Given_Empty_UserId_Should_Fail()
    {
        _sut.Validate(Command() with { UserId = Guid.Empty }).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA")]
    [InlineData("gggggggggggggggggggggggggggggggggggggggggggggggggggggggggggggggg")]
    public void Validate_Given_Invalid_Version_Should_Fail(string version)
    {
        _sut.Validate(Command(version)).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1025)]
    public void Validate_Given_Invalid_Ciphertext_Size_Should_Fail(int size)
    {
        _sut.Validate(Command(ciphertext: size)).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(512 * 1024 + 1)]
    public void Validate_Given_Invalid_Avatar_Size_Should_Fail(int size)
    {
        _sut.Validate(Command(avatar: size)).IsValid.Should().BeFalse();
    }
}
