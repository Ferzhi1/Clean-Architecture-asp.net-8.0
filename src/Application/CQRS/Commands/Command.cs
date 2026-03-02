using MediatR;

namespace Application.CQRS.Commands;

/// <summary>
/// Base class for commands
/// </summary>
/// <typeparam name="TResponse">Response type</typeparam>
public abstract class Command<TResponse> : IRequest<TResponse>
{
}

/// <summary>
/// Base class for commands without response
/// </summary>
public abstract class Command : IRequest
{
}
