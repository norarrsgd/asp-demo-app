using Common;
using User.TaskManager.Models;
using User.TaskManager.Repository.Interface;
using User.TaskManager.Services.Interface;

namespace User.TaskManager.Services;

public class UserService(IUserRepository repo) : IUserService
{
	async Task<ServiceResponse<string>> IUserService.CreateAccountAsync(UserAccount user, UserProfile profile)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
				return new()
				{
					Success = false,
					Message = "Username and password are required"
				};

			if (string.IsNullOrWhiteSpace(profile.Email))
				return new()
				{
					Success = false,
					Message = "Email is required"
				};

			if (string.IsNullOrWhiteSpace(profile.FirstName) || string.IsNullOrWhiteSpace(profile.LastName))
				return new()
				{
					Success = false,
					Message = "First name and last name are required"
				};

			UserAccount? existingUser = await repo.GetUserByUsernameAsync(user.Username);
			if (existingUser is not null)
				return new()
				{
					Success = false,
					Message = "Username already exists"
				};

			string userAccountId = Guid.CreateVersion7().ToString();
			string salt = string.Join(string.Empty, user.Username.Reverse());
			string password = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{user.Password}{salt}"));

			await repo.CreateAccountAsync(user with
			{
				Id = userAccountId,
				Password = password
			});

			string profileId = Guid.CreateVersion7().ToString();
			await repo.CreateProfileAsync(profile with
			{
				Id = profileId,
				UserAccountId = userAccountId
			});

			return new()
			{
				Success = true,
				Message = "Account created successfully",
				Data = userAccountId
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Success = false,
				Message = ex.Message
			};
		}
	}

	async Task<ServiceResponse<UserAccount>> IUserService.UpdateAccountAsync(UserAccount user)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(user.Username))
				return new()
				{
					Success = false,
					Message = "Username is required"
				};

			UserAccount? existingUser = await repo.GetUserByUsernameAsync(user.Username);
			if (existingUser is null)
				return new()
				{
					Success = false,
					Message = "User not found"
				};

			string newPassword;
			if (!string.IsNullOrWhiteSpace(user.Password))
			{
				string salt = string.Join(string.Empty, user.Username.Reverse());
				newPassword = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes($"{user.Password}{salt}"));
			}
			else
				newPassword = existingUser.Password;

			user = user with
			{
				Id = existingUser.Id,
				Password = newPassword
			};

			await repo.UpdateUserAsync(user);

			return new()
			{
				Success = true,
				Message = "Account updated successfully",
				Data = user
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Success = false,
				Message = ex.Message
			};
		}
	}

	async Task<ServiceResponse<UserAccount>> IUserService.GetAccountByUsernameAsync(string username)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(username))
				return new()
				{
					Success = false,
					Message = "Username is required"
				};

			UserAccount? existingUser = await repo.GetUserByUsernameAsync(username);
			if (existingUser is null)
				return new()
				{
					Success = false,
					Message = "User not found"
				};

			return new()
			{
				Success = true,
				Message = "Account retrieved successfully",
				Data = existingUser
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Success = false,
				Message = ex.Message
			};
		}
	}

	async Task<ServiceResponse<UserProfile>> IUserService.UpdateProfileAsync(UserProfile profile)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(profile.UserAccountId))
				return new()
				{
					Success = false,
					Message = "UserAccountId is required"
				};

			UserProfile? existingProfile = await repo.GetProfileByUserIdAsync(profile.UserAccountId);
			if (existingProfile is null)
				return new()
				{
					Success = false,
					Message = "Profile not found"
				};

			profile = profile with
			{
				Id = existingProfile.Id
			};

			await repo.UpdateProfileAsync(profile);

			return new()
			{
				Success = true,
				Message = "Profile updated successfully",
				Data = profile
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Success = false,
				Message = ex.Message
			};
		}
	}

	async Task<ServiceResponse<UserProfile>> IUserService.GetProfileByUserIdAsync(string userId)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(userId))
				return new()
				{
					Success = false,
					Message = "UserId is required"
				};

			UserProfile? existingProfile = await repo.GetProfileByUserIdAsync(userId);
			if (existingProfile is null)
				return new()
				{
					Success = false,
					Message = "Profile not found"
				};

			return new()
			{
				Success = true,
				Message = "Profile retrieved successfully",
				Data = existingProfile
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Success = false,
				Message = ex.Message
			};
		}
	}
}