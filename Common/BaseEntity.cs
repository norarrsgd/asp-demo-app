namespace Common;

public abstract record BaseEntity
{
	public string Id { get; init; } = string.Empty;
	
	public bool IsDeleted { get; init; }
	
	public DateTime? Created { get; init; }
	
	public DateTime? LastModified { get; init; }
}