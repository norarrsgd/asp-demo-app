namespace Api.TaskManager.Models;

public record TokenResponse
{
	public string AccessToken { get; init; } = string.Empty;

	public string TokenType { get; init; } = "Bearer";

	public int ExpiresIn { get; init; }

	public string Scope { get; init; } = string.Empty;
}