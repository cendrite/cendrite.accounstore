using Application.Abstractions;

namespace Application.Features.Profile.Commands.Save;

public sealed record SaveProfileCommand : ICommand
{
    public required Guid UserId { get; init; }
    public required Guid DeviceId { get; init; }
    public required string Version { get; init; }
    public required byte[] Ciphertext { get; init; }
    public byte[]? Avatar { get; init; }
}
