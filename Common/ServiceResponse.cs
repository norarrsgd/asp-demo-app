namespace Common;

public record ServiceResponse<T>
{
	public bool Success { get; init; }

	public string Message { get; init; } = string.Empty;

	public T? Data { get; init; }
}