namespace Application.Features.Profile.Queries.Get;

public sealed record GetProfileDto(byte[] Ciphertext, byte[]? Avatar);
