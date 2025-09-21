using Common;
using Microsoft.AspNetCore.Mvc;
using User.TaskManager.Models;
using User.TaskManager.Services.Interface;

namespace User.TaskManager.Endpoints;

public static class UserEndpoints
{
	public static void MapUserEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapPost("api/user", CreateUserAsync)
			.WithName(nameof(CreateUserAsync))
			.Produces<ServiceResponse<string>>()
			.RequireRateLimiting("PerIp100PerMinute")
			.AllowAnonymous();
		
		endpoints.MapPut("api/user/{userId}", UpdateUserAsync)
			.WithName(nameof(UpdateUserAsync))
			.Produces<ServiceResponse<UserAccount>>()
			.RequireAuthorization();

		endpoints.MapGet("api/user/{username}", GetUserByUsernameAsync)
			.WithName(nameof(GetUserByUsernameAsync))
			.Produces<ServiceResponse<UserAccount>>()
			.RequireAuthorization();
		
		endpoints.MapPut("api/user/profile", UpdateUserProfileAsync)
			.WithName(nameof(UpdateUserProfileAsync))
			.Produces<ServiceResponse<UserProfile>>()
			.RequireAuthorization();
		
		endpoints.MapGet("api/user/profile/{userId}", GetUserProfileByUserIdAsync)
			.WithName(nameof(GetUserProfileByUserIdAsync))
			.Produces<ServiceResponse<UserProfile>>()
			.RequireAuthorization();
	}

	private static async Task<IResult> CreateUserAsync(IUserService userService, [FromBody] UserDto userDto)
	{
		ServiceResponse<string> response = await userService.CreateAccountAsync(
			user: new()
			{
				Username = userDto.Username,
				Password = userDto.Password
			},
			profile: new()
			{
				FirstName = userDto.FirstName,
				LastName = userDto.LastName,
				Email = userDto.Email
			});

		return !response.Success ? Results.BadRequest(response) : Results.Ok(response);
	}

	private static async Task<IResult> UpdateUserAsync(IUserService userService, string userId, [FromBody] UserDto userDto)
	{
		ServiceResponse<UserAccount> response = await userService.UpdateAccountAsync(
			user: new()
			{
				Id = userId,
				Username = userDto.Username,
				Password = userDto.Password
			});

		return !response.Success ? Results.BadRequest(response) : Results.Ok(response);
	}
	
	private static async Task<IResult> GetUserByUsernameAsync(IUserService userService, string username)
	{
		ServiceResponse<UserAccount> response = await userService.GetAccountByUsernameAsync(username);

		return !response.Success ? Results.BadRequest(response) : Results.Ok(response);
	}
	
	private static async Task<IResult> UpdateUserProfileAsync(IUserService userService, [FromBody] UserProfile profile)
	{
		ServiceResponse<UserProfile> response = await userService.UpdateProfileAsync(profile);

		return !response.Success ? Results.BadRequest(response) : Results.Ok(response);
	}
	
	private static async Task<IResult> GetUserProfileByUserIdAsync(IUserService userService, string userId)
	{
		ServiceResponse<UserProfile> response = await userService.GetProfileByUserIdAsync(userId);

		return !response.Success ? Results.BadRequest(response) : Results.Ok(response);
	}
}