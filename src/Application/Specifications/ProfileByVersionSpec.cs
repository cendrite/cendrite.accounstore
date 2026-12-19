using Application.Abstractions;
using Domain.Aggregates;

internal sealed class ProfileByVersionSpec(string version) : Specification<Profile>(p => p.Version == version);
