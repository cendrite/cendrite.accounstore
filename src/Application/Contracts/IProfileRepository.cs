using Application.Abstractions;
using Domain.Aggregates;

namespace Application.Contracts;

public interface IProfileRepository : IRepository<Profile>
{
    Task<string?> GetContentTagAsync(ISpecification<Profile> spec, CancellationToken cancellationToken = default);
}
