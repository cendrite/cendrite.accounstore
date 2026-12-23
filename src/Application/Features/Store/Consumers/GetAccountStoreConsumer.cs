using Application.Contracts;
using Cendrite.Message.Contracts.Messages.AccountStore;
using Cendrite.Message.Contracts.Responses.AccountStore;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Application.Features.Store.Consumers;

public sealed class GetAccountStoreConsumer(
    IAccountStoreRepository accountStoreRepository,
    ILogger<GetAccountStoreConsumer> logger)
    : IConsumer<GetAccountStoreMessage>
{
    public async Task Consume(ConsumeContext<GetAccountStoreMessage> context)
    {
        var ct = context.CancellationToken;
        var message = context.Message;

        var store = await accountStoreRepository.GetByIdAsync(message.UserId, ct);
        if (store is null)
        {
            logger.LogWarning("No account store found for user {UserId}", message.UserId);
            await context.RespondAsync(new GetAccountStoreResponse
            {
                CorrelationId = message.CorrelationId,
                CausationId = message.Id,
                IsSuccess = false,
                Error = "No account store found",
            });
            return;
        }

        await context.RespondAsync(new GetAccountStoreResponse
        {
            CorrelationId = message.CorrelationId,
            CausationId = message.Id,
            Version = store.Version,
            Ciphertext = store.Ciphertext,
            RecoveryBox = store.RecoveryBox,
        });
    }
}
