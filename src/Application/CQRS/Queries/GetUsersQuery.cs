using Application.DTOs;

namespace Application.CQRS.Queries;

/// <summary>
/// Get all users query
/// </summary>
public class GetAllUsersQuery : Query<IEnumerable<UserDto>>
{
}

/// <summary>
/// Get user by id query
/// </summary>
public class GetUserByIdQuery : Query<UserDto>
{
    public Guid Id { get; set; }
}
