using Domain.Abstractions;
using Domain.Common;

namespace Domain.Aggregates;

public sealed class AccountStore : AggregateRoot
{
    public int Version { get; private set; }
    public byte[] Ciphertext { get; private set; } = [];

    public static readonly IReadOnlyList<int> AllowedSizes =
        [16 * 1024, 32 * 1024, 64 * 1024, 128 * 1024, 256 * 1024, 512 * 1024, 1024 * 1024];

    private AccountStore() : base(Guid.Empty) { }

    public AccountStore(Guid userId, byte[] ciphertext) : base(userId)
    {
        var result = Validate(ciphertext);
        if (!result.Success)
            throw new ArgumentException(result.Error!.Description, nameof(ciphertext));

        Ciphertext = ciphertext;
        Version = 1;
    }

    public Result Replace(int expectedVersion, byte[] ciphertext)
    {
        if (expectedVersion != Version)
            return Result.Fail(Error.Conflict($"Expected version {expectedVersion}, but the store is at version {Version}."));

        var result = Validate(ciphertext);
        if (!result.Success)
            return result;

        Ciphertext = ciphertext;
        Version++;

        return Result.Ok();
    }

    private static Result Validate(byte[] ciphertext)
    {
        if (!AllowedSizes.Contains(ciphertext.Length))
            return Result.Fail(Error.Validation("The ciphertext must be padded to one of the allowed sizes."));

        return Result.Ok();
    }
}
