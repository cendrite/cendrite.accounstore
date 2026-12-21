using Domain.Abstractions;
using Domain.Common;

namespace Domain.Aggregates;

public sealed class AccountStore : AggregateRoot
{
    public int Version { get; private set; }
    public byte[] Ciphertext { get; private set; } = [];
    public byte[] RecoveryBox { get; private set; } = [];

    public const int MaxRecoveryBoxLength = 256;

    public static readonly IReadOnlyList<int> AllowedSizes =
        [16 * 1024, 32 * 1024, 64 * 1024, 128 * 1024, 256 * 1024, 512 * 1024, 1024 * 1024];

    private AccountStore() : base(Guid.Empty) { }

    public AccountStore(Guid userId, byte[] ciphertext, byte[] recoveryBox) : base(userId)
    {
        var result = Validate(ciphertext, recoveryBox);
        if (!result.Success)
            throw new ArgumentException(result.Error!.Description);

        Ciphertext = ciphertext;
        RecoveryBox = recoveryBox;
        Version = 1;
    }

    public Result Replace(int expectedVersion, byte[] ciphertext, byte[] recoveryBox)
    {
        if (expectedVersion != Version)
            return Result.Fail(Error.Conflict($"Expected version {expectedVersion}, but the store is at version {Version}."));

        var result = Validate(ciphertext, recoveryBox);
        if (!result.Success)
            return result;

        Ciphertext = ciphertext;
        RecoveryBox = recoveryBox;
        Version++;

        return Result.Ok();
    }

    private static Result Validate(byte[] ciphertext, byte[] recoveryBox)
    {
        if (!AllowedSizes.Contains(ciphertext.Length))
            return Result.Fail(Error.Validation("The ciphertext must be padded to one of the allowed sizes."));

        if (recoveryBox.Length is 0 or > MaxRecoveryBoxLength)
            return Result.Fail(Error.Validation($"The recovery box must be between 1 and {MaxRecoveryBoxLength} bytes."));

        return Result.Ok();
    }
}
