using Application.Abstractions;

namespace Application.Features.Profile.Queries.Get;

public sealed record GetProfileQuery(string Version, string? ContentTag = null) : IQuery<GetProfileDto>;
