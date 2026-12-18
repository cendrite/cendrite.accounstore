using Domain.Common;
using Mediator;

namespace Application.Abstractions;

public interface IQuery<TResponse> : IRequest<Result<TResponse>> { }
