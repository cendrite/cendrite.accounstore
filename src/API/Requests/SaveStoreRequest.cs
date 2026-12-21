using Application.Features.Store.Commands.Save;

namespace API.Requests;

internal sealed record SaveStoreRequest
{
    public required int ExpectedVersion { get; init; }
    public required byte[] Ciphertext { get; init; }
    public required byte[] RecoveryBox { get; init; }

    public SaveStoreCommand MapToCommand(Guid userId, Guid deviceId) => new()
    {
        UserId = userId,
        DeviceId = deviceId,
        ExpectedVersion = ExpectedVersion,
        Ciphertext = Ciphertext,
        RecoveryBox = RecoveryBox
    };
}
