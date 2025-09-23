using System.Data;
using Dapper;
using Models.User;
using Repository.User.Interface;

namespace Repository.User;

public class UserRepository(IDbConnection db) : IUserRepository
{
	async Task IUserRepository.CreateAccountAsync(UserAccount user)
	{
		const string sql = """
		                   	INSERT INTO user_accounts (id, username, password, created)
		                   	VALUES (@Id, @Username, @Password, CURRENT_TIMESTAMP);
		                   """;
		await db.ExecuteAsync(sql, user);
	}

	async Task<UserAccount?> IUserRepository.GetUserByIdAsync(string id)
	{
		const string sql = """
		                   SELECT
		                       ua.id AS Id,
		                       ua.username AS Username,
		                       ua.password AS Password
		                   FROM user_accounts ua
		                   WHERE ua.id = @Id;
		                   """;
		return await db.QuerySingleOrDefaultAsync<UserAccount>(sql, new { Id = id });
	}

	async Task<UserAccount?> IUserRepository.GetUserByUsernameAsync(string username)
	{
		const string sql = """
		                   SELECT
		                       ua.id AS Id,
		                       ua.username AS Username,
		                       ua.password AS Password
		                   FROM user_accounts ua
		                   WHERE ua.username = @Username;
		                   """;
		return await db.QuerySingleOrDefaultAsync<UserAccount>(sql, new { Username = username });
	}

	async Task IUserRepository.UpdateUserAsync(UserAccount user)
	{
		const string sql = """
		                   UPDATE user_accounts SET
		                   username = @Username,
		                   password = @Password,
		                   last_modified = CURRENT_TIMESTAMP
		                   WHERE Id = @Id;
		                   """;
		await db.ExecuteAsync(sql, user);
	}

	async Task IUserRepository.DeleteUserAsync(string id)
	{
		const string sql = """
		                   UPDATE user_accounts SET
		                   is_deleted = 1,
		                   last_modified = CURRENT_TIMESTAMP
		                   WHERE Id = @Id;
		                   """;
		await db.ExecuteAsync(sql, new { Id = id });
	}

	async Task IUserRepository.CreateProfileAsync(UserProfile profile)
	{
		const string sql = """
		                   	INSERT INTO user_profiles (id, user_account_id, email, firstname, lastname, created)
		                   	VALUES (@Id, @UserAccountId, @Email, @FirstName, @LastName, CURRENT_TIMESTAMP);
		                   """;
		await db.ExecuteAsync(sql, profile);
	}

	async Task<UserProfile?> IUserRepository.GetProfileByUserIdAsync(string userAccountId)
	{
		const string sql = """
		                   SELECT
		                       up.id AS Id,
		                       up.user_account_id AS UserAccountId,
		                       up.email AS Email,
		                       up.firstName AS FirstName,
		                       up.lastName AS LastName
		                   FROM user_profiles up
		                   WHERE up.user_account_id = @UserAccountId AND is_deleted = false;
		                   """;
		return await db.QuerySingleOrDefaultAsync<UserProfile>(sql, new { UserAccountId = userAccountId });
	}

	async Task IUserRepository.UpdateProfileAsync(UserProfile profile)
	{
		const string sql = """
		                   UPDATE user_profiles SET
		                   email = @Email,
		                   firstname = @FirstName,
		                   lastname = @LastName,
		                   last_modified = CURRENT_TIMESTAMP
		                   WHERE user_account_id = @UserAccountId;
		                   """;
		await db.ExecuteAsync(sql, profile);
	}

	async Task IUserRepository.DeleteProfileAsync(string userAccountId)
	{
		const string sql = """
		                   Update user_profiles SET
		                   is_deleted = 1,
		                   last_modified = CURRENT_TIMESTAMP
		                   WHERE user_account_id = @UserAccountId;
		                   """;
		await db.ExecuteAsync(sql, new { UserAccountId = userAccountId });
	}
}