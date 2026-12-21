using Application.Abstractions;

namespace Application.Features.Store.Commands.Save;

public sealed record SaveStoreCommand : ICommand<SaveStoreDto>
{
    public required Guid UserId { get; init; }
    public required Guid DeviceId { get; init; }
    public required int ExpectedVersion { get; init; }
    public required byte[] Ciphertext { get; init; }
    public required byte[] RecoveryBox { get; init; }
}
