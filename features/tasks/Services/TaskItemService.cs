using Common;
using Models.Tasks;
using Repository.TaskItems.Interface;
using Task.Api.Services.Interface;

namespace Task.Api.Services;

/// <summary>
/// Service for managing task items. Encapsulates business logic and coordinates repository operations.
/// </summary>
public class TaskItemService(ITaskRepository taskRepository) : ITaskService
{
	/// <summary>
	/// Maps a TaskItem entity to a TaskItemDto.
	/// </summary>
	private static TaskItemDto ToDto(TaskItem entity) => new()
	{
		Id = entity.Id,
		Title = entity.Title,
		Content = entity.Content
	};

	/// <summary>
	/// Maps a TaskItemDto to a TaskItem entity.
	/// </summary>
	private static TaskItem ToEntity(TaskItemDto dto, string? id = null) => new()
	{
		Id = id ?? Guid.CreateVersion7().ToString(),
		Title = dto.Title,
		Content = dto.Content
	};

	/// <inheritdoc />
	async Task<ServiceResponse<TaskItemDto?>> ITaskService.GetTaskById(string id)
	{
		TaskItem? entity = await taskRepository.GetTaskById(id);
		if (entity == null)
		{
			return new()
			{
				Data = null,
				Message = $"Task with id {id} not found."
			};
		}

		return new() { Data = ToDto(entity) };
	}

	/// <inheritdoc />
	async Task<ServiceResponse<List<TaskItemDto>>> ITaskService.GetTasks()
	{
		List<TaskItem> entities = await taskRepository.GetTasks();
		List<TaskItemDto> dtos = entities.Select(ToDto).ToList();
		return new() { Data = dtos };
	}

	/// <inheritdoc />
	async Task<ServiceResponse<TaskItemDto>> ITaskService.CreateTask(TaskItemDto task)
	{
		if (string.IsNullOrWhiteSpace(task.Title))
		{
			return new() { Message = "Title is required." };
		}

		TaskItem entity = ToEntity(task);
		await taskRepository.CreateTask(entity);
		return new() { Data = ToDto(entity) };
	}

	/// <inheritdoc />
	public async Task<ServiceResponse<TaskItemDto>> UpdateTask(TaskItemDto task)
	{
		if (string.IsNullOrWhiteSpace(task.Id))
		{
			return new() { Message = "Id is required for update." };
		}

		TaskItem entity = ToEntity(task, task.Id);
		await taskRepository.UpdateTask(entity);
		return new() { Data = ToDto(entity) };
	}

	/// <inheritdoc />
	async Task<ServiceResponse<bool>> ITaskService.DeleteTask(string id)
	{
		await taskRepository.DeleteTask(id);
		return new() { Data = true };
	}
}