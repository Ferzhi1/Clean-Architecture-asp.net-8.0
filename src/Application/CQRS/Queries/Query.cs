using MediatR;

namespace Application.CQRS.Queries;

/// <summary>
/// Base class for queries
/// </summary>
/// <typeparam name="TResponse">Response type</typeparam>
public abstract class Query<TResponse> : IRequest<TResponse>
{
}
