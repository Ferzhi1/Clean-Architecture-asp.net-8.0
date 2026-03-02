using Application.DTOs;

namespace Application.CQRS.Commands;

/// <summary>
/// Create user command
/// </summary>
public class CreateUserCommand : Command<UserDto>
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
