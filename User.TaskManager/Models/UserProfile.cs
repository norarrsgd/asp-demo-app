using Common;

namespace User.TaskManager.Models;

public record UserProfile : BaseEntity
{
	public string UserAccountId { get; init; } = null!;

	public string Email { get; init; } = null!;

	public string FirstName { get; init; } = null!;

	public string LastName { get; init; } = null!;
}