namespace Api.TaskManager.Models;

public record ClientCredential
{
	public string ClientId { get; init; } = string.Empty;
	
	public string ClientSecret { get; init; } = string.Empty;
	
	public string Name { get; init; } = string.Empty;
}