using Application.Abstractions;
using Application.Contracts;
using Application.Exceptions;
using Domain.Common;

namespace Application.Features.Profile.Commands.Save;

public sealed class SaveProfileCommandHandler(
    IProfileRepository profileRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<SaveProfileCommand>
{
    public async ValueTask<Result> Handle(SaveProfileCommand command, CancellationToken cancellationToken)
    {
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

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException e)
        {
            return Result.Fail(Error.Conflict(e.Message));
        }

        return Result.Ok();
    }
}
