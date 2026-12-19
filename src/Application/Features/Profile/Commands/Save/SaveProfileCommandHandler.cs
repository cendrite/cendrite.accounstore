using Application.Abstractions;
using Application.Contracts;
using Domain.Common;

namespace Application.Features.Profile.Commands.Save;

public sealed class SaveProfileCommandHandler(
    IProfileRepository profileRepository,
    IRemovedDeviceRepository removedDeviceRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<SaveProfileCommand>
{
    public async ValueTask<Result> Handle(SaveProfileCommand command, CancellationToken cancellationToken)
    {
        if (await removedDeviceRepository.GetByIdAsync(command.DeviceId, cancellationToken) is not null)
            return Result.Fail(Error.Unauthorized());

        var profile = await profileRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (profile is null)
        {
            await profileRepository.CreateAsync(
                new Domain.Aggregates.Profile(command.UserId, command.Version, command.Ciphertext, command.Avatar),
                cancellationToken);
        }
        else
        {
            var replaced = profile.Replace(command.Version, command.Ciphertext, command.Avatar);
            if (!replaced.Success)
                return replaced;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}
