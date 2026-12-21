using Application.Features.Store.Commands.Save;
using FluentAssertions;

namespace Test.Unit.StoreTest;

public class SaveStoreCommandValidatorTest
{
    private readonly SaveStoreCommandValidator _sut = new();

    private static SaveStoreCommand Command(Guid? userId = null, int expectedVersion = 0, int size = 16 * 1024) => new()
    {
        UserId = userId ?? Guid.NewGuid(),
        DeviceId = Guid.NewGuid(),
        ExpectedVersion = expectedVersion,
        Ciphertext = new byte[size],
        RecoveryBox = new byte[32]
    };

    [Fact]
    public void Validate_Given_Valid_Command_Should_Pass()
    {
        _sut.Validate(Command()).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_Given_Empty_UserId_Should_Fail()
    {
        _sut.Validate(Command(userId: Guid.Empty)).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Validate_Given_Negative_Version_Should_Fail()
    {
        _sut.Validate(Command(expectedVersion: -1)).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    [InlineData(2 * 1024 * 1024)]
    public void Validate_Given_Size_Not_Allowed_Should_Fail(int size)
    {
        _sut.Validate(Command(size: size)).IsValid.Should().BeFalse();
    }
}
