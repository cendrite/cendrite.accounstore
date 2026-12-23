using Application.Abstractions;
using Application.Contracts;
using Cendrite.Message.Contracts.Messages.AccountStore;
using Cendrite.Message.Contracts.Responses.AccountStore;
using Domain.Aggregates;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Application.Features.Store.Consumers;

public sealed class CreateProfileAccountConsumer(
    IAccountStoreRepository accountStoreRepository,
    IProfileRepository profileRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateProfileAccountConsumer> logger)
    : IConsumer<CreateProfileAccountMessage>
{
    public async Task Consume(ConsumeContext<CreateProfileAccountMessage> context)
    {
        var ct = context.CancellationToken;
        var message = context.Message;

        try
        {
            if (await accountStoreRepository.GetByIdAsync(message.UserId, ct) is null)
            {
                await accountStoreRepository.CreateAsync(new AccountStore(message.UserId, message.Ciphertext, message.RecoveryBox), ct);
                await profileRepository.CreateAsync(new Domain.Aggregates.Profile(message.UserId, message.ProfileVersion, message.ProfileCiphertext, null), ct);
                await unitOfWork.SaveChangesAsync(ct);
            }

            await context.RespondAsync(new CreateProfileAccountResponse
            {
                CorrelationId = message.CorrelationId,
                CausationId = message.Id,
                IsSuccess = true,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception occured while creating the profile and account store for user {UserId}", message.UserId);
            await context.RespondAsync(new CreateProfileAccountResponse
            {
                CorrelationId = message.CorrelationId,
                CausationId = message.Id,
                IsSuccess = false,
                Error = "Could not create the profile and account store",
            });
            throw;
        }
    }
}
