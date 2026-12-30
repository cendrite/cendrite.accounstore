using System.Security.Cryptography;
using Domain.Abstractions;
using Domain.Common;

namespace Domain.Aggregates;

public sealed class Profile : AggregateRoot
{
    public string Version { get; private set; } = null!;
    public byte[] Ciphertext { get; private set; } = [];
    public byte[]? Avatar { get; private set; }
    public string ContentTag { get; private set; } = null!;

    public const int VersionLength = 64;
    public const int ContentTagLength = 64;
    public const int MaxCiphertextLength = 1024;
    public const int MaxAvatarLength = 512 * 1024;

    private Profile() : base(Guid.Empty) { }

    public Profile(Guid userId, string version, byte[] ciphertext, byte[]? avatar) : base(userId)
    {
        var result = Replace(version, ciphertext, avatar);
        if (!result.Success)
            throw new ArgumentException(result.Error!.Description);
    }

    public Result Replace(string version, byte[] ciphertext, byte[]? avatar)
    {
        if (version.Length != VersionLength || !version.All(char.IsAsciiHexDigitLower))
            return Result.Fail(Error.Validation($"The version must be {VersionLength} lowercase hex characters."));

        if (ciphertext.Length is 0 or > MaxCiphertextLength)
            return Result.Fail(Error.Validation($"The ciphertext must be between 1 and {MaxCiphertextLength} bytes."));

        if (avatar is { Length: 0 or > MaxAvatarLength })
            return Result.Fail(Error.Validation($"The avatar must be between 1 and {MaxAvatarLength} bytes."));

        Version = version;
        Ciphertext = ciphertext;
        Avatar = avatar;
        ContentTag = Convert.ToHexStringLower(SHA256.HashData([.. ciphertext, .. avatar ?? []]));

        return Result.Ok();
    }
}
