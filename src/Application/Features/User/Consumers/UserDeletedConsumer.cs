using Application.Abstractions;
using Application.Contracts;
using Cendrite.Message.Contracts.Messages.User;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Application.Features.User.Consumers;

public sealed class UserDeletedConsumer(
    IAccountStoreRepository accountStoreRepository,
    IProfileRepository profileRepository,
    IUnitOfWork unitOfWork,
    ILogger<UserDeletedConsumer> logger)
    : IConsumer<UserDeletedMessage>
{
    public async Task Consume(ConsumeContext<UserDeletedMessage> context)
    {
        var ct = context.CancellationToken;

        try
        {
            if (await accountStoreRepository.GetByIdAsync(context.Message.UserId, ct) is { } store)
                await accountStoreRepository.DeleteAsync(store, ct);

            if (await profileRepository.GetByIdAsync(context.Message.UserId, ct) is { } profile)
                await profileRepository.DeleteAsync(profile, ct);

            await unitOfWork.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "An exception occured while trying to process user deleted event");
            throw;
        }
    }
}
