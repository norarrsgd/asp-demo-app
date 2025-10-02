namespace Models.Tasks;

public record TaskItem : BaseEntity
{
	public string Title { get; init; } = string.Empty;
	
	public string Content { get; init; } = string.Empty;
}