namespace Application.Features.Store.Queries.Get;

public sealed record GetStoreDto(int Version, byte[] Ciphertext, byte[] RecoveryBox);
