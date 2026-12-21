using Application.Abstractions;
using Application.Contracts;
using Cendrite.Message.Contracts.Messages.AccountStore;
using Cendrite.Message.Contracts.Responses.AccountStore;
using Domain.Aggregates;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Application.Features.Store.Consumers;

public sealed class CreateAccountStoreConsumer(
    IAccountStoreRepository accountStoreRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateAccountStoreConsumer> logger)
    : IConsumer<CreateAccountStoreMessage>
{
    public async Task Consume(ConsumeContext<CreateAccountStoreMessage> context)
    {
        var ct = context.CancellationToken;
        var message = context.Message;

        try
        {
            if (await accountStoreRepository.GetByIdAsync(message.UserId, ct) is null)
            {
                await accountStoreRepository.CreateAsync(new AccountStore(message.UserId, message.Ciphertext, message.RecoveryBox), ct);
                await unitOfWork.SaveChangesAsync(ct);
            }

            await context.RespondAsync(new CreateAccountStoreResponse
            {
                CorrelationId = message.CorrelationId,
                CausationId = message.Id,
                IsSuccess = true,
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception occured while creating the account store for user {UserId}", message.UserId);
            await context.RespondAsync(new CreateAccountStoreResponse
            {
                CorrelationId = message.CorrelationId,
                CausationId = message.Id,
                IsSuccess = false,
                Error = "Could not create the account store",
            });
            throw;
        }
    }
}
