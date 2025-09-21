using Common;

namespace User.TaskManager.Models;

public record UserAccount : BaseEntity
{
	public string Username { get; init; } = null!;

	public string Password { get; init; } = null!;
}