using Application.Abstractions;
using Application.Contracts;
using Domain.Aggregates;
using Domain.Common;

namespace Application.Features.Store.Queries.Get;

public sealed class GetStoreQueryHandler(
    IAccountStoreRepository accountStoreRepository,
    IRemovedDeviceRepository removedDeviceRepository)
    : IQueryHandler<GetStoreQuery, GetStoreDto>
{
    public async ValueTask<Result<GetStoreDto>> Handle(GetStoreQuery query, CancellationToken cancellationToken)
    {
        if (await removedDeviceRepository.GetByIdAsync(query.DeviceId, cancellationToken) is not null)
            return Result.Fail<GetStoreDto>(Error.Unauthorized());

        var store = await accountStoreRepository.GetByIdAsync(query.UserId, cancellationToken);
        if (store is null)
            return Result.Fail<GetStoreDto>(Error.NotFound<AccountStore>(query.UserId.ToString()));

        return Result.Ok(new GetStoreDto(store.Version, store.Ciphertext, store.RecoveryBox));
    }
}
