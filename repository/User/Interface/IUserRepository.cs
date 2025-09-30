using Models.User;

namespace Repository.User.Interface;

public interface IUserRepository
{
	public Task CreateAccountAsync(UserAccount user);

	public Task<UserAccount?> GetUserByIdAsync(string id);

	public Task<UserAccount?> GetUserByUsernameAsync(string username);
	
	public Task UpdateUserAsync(UserAccount user);
	
	public Task DeleteUserAsync(string id);
	
	public Task CreateProfileAsync(UserProfile profile);
	
	public Task<UserProfile?> GetProfileByUserIdAsync(string userAccountId);
	
	public Task UpdateProfileAsync(UserProfile profile);
	
	public Task DeleteProfileAsync(string userAccountId);
}