namespace Application.Features.Profile.Queries.Get;

public sealed record ProfileContentDto(byte[] Ciphertext, byte[]? Avatar);
