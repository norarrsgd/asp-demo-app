namespace Api.TaskManager.Models;

public record TokenRequest
{
	public string GrantType { get; init; } = Constants.GrantTypes.ClientCredentials;
	
	public string RefreshToken { get; init; } = string.Empty;

	public string ClientId { get; init; } = string.Empty;

	public string ClientSecret { get; init; } = string.Empty;

	public string Username { get; init; } = string.Empty;

	public string Password { get; init; } = string.Empty;
}