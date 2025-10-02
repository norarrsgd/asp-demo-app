namespace Repository.TaskItems.Interface;

public interface ITaskRepository
{
	public Task CreateTask(Models.Tasks.TaskItem task);
	
	public Task UpdateTask(Models.Tasks.TaskItem task);
	
	public Task DeleteTask(string id);
	
	public Task<Models.Tasks.TaskItem?> GetTaskById(string id);
	
	public Task<List<Models.Tasks.TaskItem>> GetTasks();
}