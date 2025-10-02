namespace Models.Tasks;

public record TaskItemDto
{
	public string Id { get; init; } = string.Empty;
	
	public string Title { get; init; } = string.Empty;
	
	public string Content { get; init; } = string.Empty;
}