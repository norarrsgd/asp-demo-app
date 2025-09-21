namespace User.TaskManager.Models;

public record UserDto
{
	public string UserId { get; init; } = string.Empty;
	
	public string Username { get; init; } = string.Empty;
	
	public string Password { get; init; } = string.Empty;
	
	public string Email { get; init; } = string.Empty;
	
	public string FirstName { get; init; } = string.Empty;
	
	public string LastName { get; init; } = string.Empty;
}