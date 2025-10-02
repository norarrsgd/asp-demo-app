using Common;
using Models.Tasks;

namespace Task.Api.Services.Interface;

public interface ITaskService
{
	public Task<ServiceResponse<TaskItemDto?>> GetTaskById(string id);
	
	public Task<ServiceResponse<List<TaskItemDto>>> GetTasks();
	
	public Task<ServiceResponse<TaskItemDto>> CreateTask(TaskItemDto task);
	
	public Task<ServiceResponse<TaskItemDto>> UpdateTask(TaskItemDto task);
	
	public Task<ServiceResponse<bool>> DeleteTask(string id);
}