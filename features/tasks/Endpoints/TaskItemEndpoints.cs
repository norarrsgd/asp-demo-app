using Common;
using Microsoft.AspNetCore.Mvc;
using Models.Tasks;
using Task.Api.Services.Interface;

namespace Task.Api.Endpoints;

public static class TaskItemEndpoints
{
	public static void MapTaskItemEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapGet("api/tasks", GetTasks)
			.WithName(nameof(GetTasks))
			.RequireAuthorization();

		endpoints.MapGet("api/tasks/{id}", GetTaskById)
			.WithName(nameof(GetTaskById))
			.RequireAuthorization();

		endpoints.MapPost("api/tasks", CreateTask)
			.WithName(nameof(CreateTask))
			.RequireAuthorization();

		endpoints.MapPut("api/tasks/{id}", UpdateTask)
			.WithName(nameof(UpdateTask))
			.RequireAuthorization();

		endpoints.MapDelete("api/tasks/{id}", DeleteTask)
			.WithName(nameof(DeleteTask))
			.RequireAuthorization();
	}

	private static async Task<IResult> GetTasks(ITaskService taskService)
	{
		ServiceResponse<List<TaskItemDto>> response = await taskService.GetTasks();
		return Results.Json(response, statusCode: (int)response.Http);
	}

	private static async Task<IResult> GetTaskById([FromRoute] string id, ITaskService taskService)
	{
		ServiceResponse<TaskItemDto?> response = await taskService.GetTaskById(id);
		return Results.Json(response, statusCode: (int)response.Http);
	}

	private static async Task<IResult> CreateTask([FromBody] TaskItemDto task, ITaskService taskService)
	{
		ServiceResponse<TaskItemDto> response = await taskService.CreateTask(task);
		return Results.Json(response, statusCode: (int)response.Http);
	}

	private static async Task<IResult> UpdateTask([FromRoute] string id, [FromBody] TaskItemDto task, ITaskService taskService)
	{
		// Ensure the ID from the route matches the DTO
		TaskItemDto taskWithId = task with { Id = id };

		ServiceResponse<TaskItemDto> response = await taskService.UpdateTask(taskWithId);
		return Results.Json(response, statusCode: (int)response.Http);
	}

	private static async Task<IResult> DeleteTask([FromRoute] string id, ITaskService taskService)
	{
		ServiceResponse<bool> response = await taskService.DeleteTask(id);
		return Results.Json(response, statusCode: (int)response.Http);
	}
}