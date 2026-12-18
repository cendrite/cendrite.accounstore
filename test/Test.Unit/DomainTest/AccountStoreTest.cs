using Domain.Aggregates;
using Domain.Common;
using FluentAssertions;

namespace Test.Unit.DomainTest;

public class AccountStoreTest
{
    private readonly AccountStore _sut = new(Guid.NewGuid());

    [Fact]
    public void Replace_Given_Current_Version_And_Allowed_Size_Should_Store_And_Bump_Version()
    {
        var ciphertext = new byte[16 * 1024];

        var result = _sut.Replace(0, ciphertext);

        result.Success.Should().BeTrue();
        _sut.Version.Should().Be(1);
        _sut.Ciphertext.Should().BeSameAs(ciphertext);
    }

    [Fact]
    public void Replace_Given_Stale_Version_Should_Conflict_And_Keep_State()
    {
        _sut.Replace(0, new byte[16 * 1024]);

        var result = _sut.Replace(0, new byte[32 * 1024]);

        result.Error!.Type.Should().Be(ErrorType.Conflict);
        _sut.Version.Should().Be(1);
        _sut.Ciphertext.Should().HaveCount(16 * 1024);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(16 * 1024 - 1)]
    [InlineData(2 * 1024 * 1024)]
    public void Replace_Given_Size_Not_Allowed_Should_Fail(int size)
    {
        var result = _sut.Replace(0, new byte[size]);

        result.Error!.Type.Should().Be(ErrorType.Validation);
        _sut.Version.Should().Be(0);
    }
}
