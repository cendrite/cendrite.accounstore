using Application.Features.Profile.Commands.Save;

namespace API.Requests;

internal sealed record SaveProfileRequest
{
    public required string Version { get; init; }
    public required byte[] Ciphertext { get; init; }
    public byte[]? Avatar { get; init; }

    public SaveProfileCommand MapToCommand(Guid userId, Guid deviceId) => new()
    {
        UserId = userId,
        DeviceId = deviceId,
        Version = Version,
        Ciphertext = Ciphertext,
        Avatar = Avatar
    };
}
