using Domain.Aggregates;
using Domain.Common;
using FluentAssertions;

namespace Test.Unit.DomainTest;

public class AccountStoreTest
{
    private readonly AccountStore _sut = new(Guid.NewGuid(), new byte[16 * 1024], new byte[32]);

    [Fact]
    public void Constructor_Should_Store_The_Ciphertext_At_Version_One()
    {
        var userId = Guid.NewGuid();
        var ciphertext = new byte[32 * 1024];

        var store = new AccountStore(userId, ciphertext, new byte[32]);

        store.Id.Should().Be(userId);
        store.Version.Should().Be(1);
        store.Ciphertext.Should().BeSameAs(ciphertext);
    }

    [Fact]
    public void Constructor_Given_Size_Not_Allowed_Should_Throw()
    {
        var act = () => new AccountStore(Guid.NewGuid(), new byte[100], new byte[32]);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Replace_Given_Current_Version_And_Allowed_Size_Should_Store_And_Bump_Version()
    {
        var ciphertext = new byte[64 * 1024];

        var result = _sut.Replace(1, ciphertext, new byte[32]);

        result.Success.Should().BeTrue();
        _sut.Version.Should().Be(2);
        _sut.Ciphertext.Should().BeSameAs(ciphertext);
    }

    [Fact]
    public void Replace_Given_Stale_Version_Should_Conflict_And_Keep_State()
    {
        _sut.Replace(1, new byte[32 * 1024], new byte[32]);

        var result = _sut.Replace(1, new byte[64 * 1024], new byte[32]);

        result.Error!.Type.Should().Be(ErrorType.Conflict);
        _sut.Version.Should().Be(2);
        _sut.Ciphertext.Should().HaveCount(32 * 1024);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(16 * 1024 - 1)]
    [InlineData(2 * 1024 * 1024)]
    public void Replace_Given_Size_Not_Allowed_Should_Fail(int size)
    {
        var result = _sut.Replace(1, new byte[size], new byte[32]);

        result.Error!.Type.Should().Be(ErrorType.Validation);
        _sut.Version.Should().Be(1);
    }
}
