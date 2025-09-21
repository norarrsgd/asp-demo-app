using System.Data;
using Dapper;
using User.TaskManager.Models;
using User.TaskManager.Repository.Interface;

namespace User.TaskManager.Repository;

public class UserRepository(IDbConnection db) : IUserRepository
{
	async Task IUserRepository.CreateAccountAsync(UserAccount user)
	{
		const string sql = """
		                   	INSERT INTO UserAccounts (username, password, created)
		                   	VALUES (@Username, @Password, CURRENT_TIMESTAMP);
		                   """;
		await db.ExecuteAsync(sql, user);
	}

	async Task<UserAccount?> IUserRepository.GetUserByUsernameAsync(string username)
	{
		const string sql = "SELECT * FROM UserAccounts WHERE username = @Username;";
		return await db.QuerySingleOrDefaultAsync<UserAccount>(sql, new { Email = username });
	}

	async Task IUserRepository.UpdateUserAsync(UserAccount user)
	{
		const string sql = """
		                   UPDATE UserAccounts SET
		                   password = @Password,
		                   last_modified = CURRENT_TIMESTAMP
		                   WHERE Id = @Id;
		                   """;
		await db.ExecuteAsync(sql, user);
	}

	async Task IUserRepository.DeleteUserAsync(string id)
	{
		const string sql = """
		                   Update UserAccounts SET
		                   is_deleted = 1,
		                   last_modified = CURRENT_TIMESTAMP
		                   WHERE Id = @Id;
		                   """;
		await db.ExecuteAsync(sql, new { Id = id });
	}

	async Task IUserRepository.CreateProfileAsync(UserProfile profile)
	{
		const string sql = """
		                   	INSERT INTO UserProfiles (user_account_id, email, firstName, lastName, created)
		                   	VALUES (@UserAccountId, @Email, @FirstName, @LastName, CURRENT_TIMESTAMP);
		                   """;
		await db.ExecuteAsync(sql, profile);
	}

	async Task<UserProfile?> IUserRepository.GetProfileByUserIdAsync(string userAccountId)
	{
		const string sql = "SELECT * FROM UserProfiles WHERE user_account_id = @UserAccountId;";
		return await db.QuerySingleOrDefaultAsync<UserProfile>(sql, new { UserAccountId = userAccountId });
	}

	async Task IUserRepository.UpdateProfileAsync(UserProfile profile)
	{
		const string sql = """
		                   UPDATE UserProfiles SET
		                   email = @Email,
		                   firstName = @FirstName,
		                   lastName = @LastName,
		                   last_modified = CURRENT_TIMESTAMP
		                   WHERE user_account_id = @UserAccountId;
		                   """;
		await db.ExecuteAsync(sql, profile);
	}

	async Task IUserRepository.DeleteProfileAsync(string userAccountId)
	{
		const string sql = """
		                   Update UserProfiles SET
		                   is_deleted = 1,
		                   last_modified = CURRENT_TIMESTAMP
		                   WHERE user_account_id = @UserAccountId;
		                   """;
		await db.ExecuteAsync(sql, new { UserAccountId = userAccountId });
	}
}