namespace Api.TaskManager.Models;

public record TokenResponse
{
	public string AccessToken { get; init; } = string.Empty;

	public string TokenType { get; init; } = Constants.AuthType;

	public int ExpiresIn { get; init; }

	public string Scope { get; init; } = string.Empty;
	
	public string? RefreshToken { get; init; }
}