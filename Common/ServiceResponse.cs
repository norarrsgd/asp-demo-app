using System.Net;
using System.Text.Json.Serialization;

namespace Common;

public record ServiceResponse<T>
{
	[JsonIgnore] public HttpStatusCode Http { get; init; } = HttpStatusCode.OK;

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? Message { get; init; }

	public T? Data { get; init; }
}