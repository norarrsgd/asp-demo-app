using System.Data;
using Dapper;
using Models.Tasks;
using Repository.TaskItems.Interface;

namespace Repository.TaskItems;

public class TaskRepository(IDbConnection db) : ITaskRepository
{
	async Task ITaskRepository.CreateTask(TaskItem task)
	{
		const string sql = """
		                   	INSERT INTO task_items (id, title, content, created)
		                   	VALUES (@Id, @Username, @Password, CURRENT_TIMESTAMP);
		                   """;
		await db.ExecuteAsync(sql, task);
	}

	async Task ITaskRepository.UpdateTask(TaskItem task)
	{
		const string sql = """
		                   UPDATE task_items SET
		                   		title = @Title,
		                   		content = @Content,
		                   		last_modified = CURRENT_TIMESTAMP
		                   	WHERE id = @Id
		                   """;
		await db.ExecuteAsync(sql, task);
	}

	async Task ITaskRepository.DeleteTask(string id)
	{
		const string sql = """
		                   UPDATE task_items SET
		                   		is_deleted = true,
		                   		last_modified = CURRENT_TIMESTAMP
		                   	WHERE id = @Id
		                   """;
		await db.ExecuteAsync(sql, new { Id = id });
	}

	async Task<TaskItem?> ITaskRepository.GetTaskById(string id)
	{
		const string sql = """
		                   SELECT
								ti.id,
								ti.Title,
								ti.Content
							FROM task_items ti
		                   	WHERE ti.id = @Id
""";
		return await db.QuerySingleOrDefaultAsync<TaskItem>(sql, new { Id = id });
	}

	async Task<List<TaskItem>> ITaskRepository.GetTasks()
	{
		const string sql = """
							SELECT
			                   ti.id,
			                   ti.Title,
			                   ti.Content
		                   FROM task_items ti
""";
		return (await db.QueryAsync<TaskItem>(sql)).ToList();
	}
}