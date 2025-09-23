using System.Net;
using Models.User;
using Repository.User.Interface;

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
					Http = HttpStatusCode.BadRequest,
					Message = "Username and password are required"
				};

			if (string.IsNullOrWhiteSpace(profile.Email))
				return new()
				{
					Http = HttpStatusCode.BadRequest,
					Message = "Email is required"
				};

			if (string.IsNullOrWhiteSpace(profile.FirstName) || string.IsNullOrWhiteSpace(profile.LastName))
				return new()
				{
					Http = HttpStatusCode.BadRequest,
					Message = "First name and last name are required"
				};

			UserAccount? existingUser = await repo.GetUserByUsernameAsync(user.Username);
			if (existingUser is not null)
				return new()
				{
					Http = HttpStatusCode.Conflict,
					Message = "Username already exists"
				};

			string userAccountId = Guid.CreateVersion7().ToString();
			await repo.CreateAccountAsync(user with
			{
				Id = userAccountId,
				Password = user.HashedPassword ?? user.Password
			});

			string profileId = Guid.CreateVersion7().ToString();
			await repo.CreateProfileAsync(profile with
			{
				Id = profileId,
				UserAccountId = userAccountId
			});

			return new()
			{
				Message = "Account created successfully",
				Data = userAccountId
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Http = HttpStatusCode.InternalServerError,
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
					Http = HttpStatusCode.BadRequest,
					Message = "Username is required"
				};

			UserAccount? existingUser = await repo.GetUserByIdAsync(user.Id);
			if (existingUser is null)
				return new()
				{
					Http = HttpStatusCode.NotFound,
					Message = "User not found"
				};
			
			UserAccount? duplicateUser = await repo.GetUserByUsernameAsync(user.Username);
			if (duplicateUser is not null && duplicateUser.Id != user.Id)
				return new()
				{
					Http = HttpStatusCode.Conflict,
					Message = "Username already exists"
				};

			user = user with
			{
				Id = existingUser.Id,
				Password = user.HashedPassword ?? existingUser.Password
			};

			await repo.UpdateUserAsync(user);

			return new()
			{
				Message = "Account updated successfully",
				Data = user
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Http = HttpStatusCode.InternalServerError,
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
					Http = HttpStatusCode.BadRequest,
					Message = "Username is required"
				};

			UserAccount? existingUser = await repo.GetUserByUsernameAsync(username);
			if (existingUser is null)
				return new()
				{
					Http = HttpStatusCode.NotFound,
					Message = "User not found"
				};

			return new()
			{
				Message = "Account retrieved successfully",
				Data = existingUser
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Http = HttpStatusCode.InternalServerError,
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
					Http = HttpStatusCode.BadRequest,
					Message = "UserAccountId is required"
				};

			UserProfile? existingProfile = await repo.GetProfileByUserIdAsync(profile.UserAccountId);
			if (existingProfile is null)
				return new()
				{
					Http = HttpStatusCode.NotFound,
					Message = "Profile not found"
				};

			profile = profile with
			{
				Id = existingProfile.Id
			};

			await repo.UpdateProfileAsync(profile);

			return new()
			{
				Message = "Profile updated successfully",
				Data = profile
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Http = HttpStatusCode.InternalServerError,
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
					Http = HttpStatusCode.BadRequest,
					Message = "UserId is required"
				};

			UserProfile? existingProfile = await repo.GetProfileByUserIdAsync(userId);
			if (existingProfile is null)
				return new()
				{
					Http = HttpStatusCode.NotFound,
					Message = "Profile not found"
				};

			return new()
			{
				Message = "Profile retrieved successfully",
				Data = existingProfile
			};
		}
		catch (Exception ex)
		{
			return new()
			{
				Http = HttpStatusCode.InternalServerError,
				Message = ex.Message
			};
		}
	}
}