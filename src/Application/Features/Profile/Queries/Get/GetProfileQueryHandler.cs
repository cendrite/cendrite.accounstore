using Application.Abstractions;
using Application.Contracts;
using Domain.Common;

namespace Application.Features.Profile.Queries.Get;

public sealed class GetProfileQueryHandler(IProfileRepository profileRepository) : IQueryHandler<GetProfileQuery, GetProfileDto>
{
    public async ValueTask<Result<GetProfileDto>> Handle(GetProfileQuery query, CancellationToken cancellationToken)
    {
        if (query.ContentTag is not null)
        {
            var contentTag = await profileRepository.GetContentTagAsync(new ProfileByVersionSpec(query.Version), cancellationToken);
            if (contentTag is null)
                return Result.Fail<GetProfileDto>(Error.NotFound<Domain.Aggregates.Profile>(query.Version));

            if (contentTag == query.ContentTag)
                return Result.Ok(new GetProfileDto(contentTag, null));
        }

        var profile = await profileRepository.GetAsync(new ProfileByVersionSpec(query.Version), cancellationToken);
        if (profile is null)
            return Result.Fail<GetProfileDto>(Error.NotFound<Domain.Aggregates.Profile>(query.Version));

        return Result.Ok(new GetProfileDto(profile.ContentTag, new ProfileContentDto(profile.Ciphertext, profile.Avatar)));
    }
}
