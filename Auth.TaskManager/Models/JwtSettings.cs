namespace Api.TaskManager.Models;

public record JwtSettings
{
	public string SecretKey { get; init; } = string.Empty;
	
	public string Issuer { get; init; } = string.Empty;
	
	public string Audience { get; init; } = string.Empty;
	
	public int ExpirationMinutes { get; init; } = 30;
	
	public int RefreshTokenExpirationMinutes { get; init; } = 60;
}