using Application.Abstractions;
using Application.Contracts;
using Domain.Common;

namespace Application.Features.Profile.Queries.Get;

public sealed class GetProfileQueryHandler(IProfileRepository profileRepository) : IQueryHandler<GetProfileQuery, GetProfileDto>
{
    public async ValueTask<Result<GetProfileDto>> Handle(GetProfileQuery query, CancellationToken cancellationToken)
    {
        var profile = await profileRepository.GetAsync(new ProfileByVersionSpec(query.Version), cancellationToken);
        if (profile is null)
            return Result.Fail<GetProfileDto>(Error.NotFound<Domain.Aggregates.Profile>(query.Version));

        return Result.Ok(new GetProfileDto(profile.Ciphertext, profile.Avatar));
    }
}
