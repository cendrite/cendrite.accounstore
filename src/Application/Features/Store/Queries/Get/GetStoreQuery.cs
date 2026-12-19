using Application.Abstractions;

namespace Application.Features.Store.Queries.Get;

public sealed record GetStoreQuery(Guid UserId, Guid DeviceId) : IQuery<GetStoreDto>;
