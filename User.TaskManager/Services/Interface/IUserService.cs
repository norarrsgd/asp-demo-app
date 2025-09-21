using Common;
using User.TaskManager.Models;

namespace User.TaskManager.Services.Interface;

public interface IUserService
{
	public Task<ServiceResponse<string>> CreateAccountAsync(UserAccount user, UserProfile profile);
	
	public Task<ServiceResponse<UserAccount>> UpdateAccountAsync(UserAccount user);
	
	public Task<ServiceResponse<UserAccount>> GetAccountByUsernameAsync(string username);
	
	public Task<ServiceResponse<UserProfile>> UpdateProfileAsync(UserProfile profile);
	
	public Task<ServiceResponse<UserProfile>> GetProfileByUserIdAsync(string userId);
}