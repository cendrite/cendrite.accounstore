using Application.Abstractions;
using Application.Contracts;
using Application.Exceptions;
using Domain.Aggregates;
using Domain.Common;

namespace Application.Features.Store.Commands.Save;

public sealed class SaveStoreCommandHandler(
    IAccountStoreRepository accountStoreRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<SaveStoreCommand, SaveStoreDto>
{
    public async ValueTask<Result<SaveStoreDto>> Handle(SaveStoreCommand command, CancellationToken cancellationToken)
    {
        var store = await accountStoreRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (store is null)
        {
            if (command.ExpectedVersion != 0)
                return Result.Fail<SaveStoreDto>(Error.Conflict($"Expected version {command.ExpectedVersion}, but there is no store yet."));

            store = await accountStoreRepository.CreateAsync(new AccountStore(command.UserId, command.Ciphertext), cancellationToken);
        }
        else
        {
            var replaced = store.Replace(command.ExpectedVersion, command.Ciphertext);
            if (!replaced.Success)
                return Result.Fail<SaveStoreDto>(replaced.Error);
        }

        try
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (ConcurrencyConflictException e)
        {
            return Result.Fail<SaveStoreDto>(Error.Conflict(e.Message));
        }

        return Result.Ok(new SaveStoreDto(store.Version));
    }
}
