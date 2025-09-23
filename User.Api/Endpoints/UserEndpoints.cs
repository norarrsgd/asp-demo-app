using Microsoft.AspNetCore.Mvc;
using Models.User;
using User.Api.Services.Interface;

namespace User.Api.Endpoints;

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

		endpoints.MapPut("api/user/{userId}/profile", UpdateUserProfileAsync)
			.WithName(nameof(UpdateUserProfileAsync))
			.Produces<ServiceResponse<UserProfile>>()
			.RequireAuthorization();

		endpoints.MapGet("api/user/{userId}", GetUserByIdAsync)
			.WithName(nameof(GetUserByIdAsync))
			.Produces<ServiceResponse<UserProfile>>()
			.RequireAuthorization();
	}

	private static async Task<IResult> CreateUserAsync(IUserService userService, [FromBody] UserDto userDto)
	{
		ServiceResponse<string> response = await userService.CreateAccountAsync(
			user: new()
			{
				Username = userDto.Username,
				Password = userDto.Password ?? string.Empty
			},
			profile: new()
			{
				FirstName = userDto.FirstName ?? string.Empty,
				LastName = userDto.LastName ?? string.Empty,
				Email = userDto.Email ?? string.Empty
			});

		return Results.Json(response.Data, statusCode: (int)response.Http);
	}

	private static async Task<IResult> UpdateUserAsync(IUserService userService, [FromRoute] string userId, [FromBody] UserDto userDto)
	{
		ServiceResponse<UserAccount> response = await userService.UpdateAccountAsync(
			user: new()
			{
				Id = userId,
				Username = userDto.Username,
				Password = userDto.Password ?? string.Empty
			});

		return Results.Json(response.Data, statusCode: (int)response.Http);
	}

	private static async Task<IResult> UpdateUserProfileAsync(IUserService userService, [FromRoute] string userId, [FromBody] UserDto userDto)
	{
		ServiceResponse<UserProfile> response = await userService.UpdateProfileAsync(
			profile: new()
			{
				UserAccountId = userId,
				Email = userDto.Email ?? string.Empty,
				FirstName = userDto.FirstName ?? string.Empty,
				LastName = userDto.LastName ?? string.Empty
			});
		return Results.Json(response.Data, statusCode: (int)response.Http);
	}

	private static async Task<IResult> GetUserByIdAsync(IUserService userService, string userId)
	{
		ServiceResponse<UserDto> response = await userService.GetUserByIdAsync(userId);
		return Results.Json(response.Data, statusCode: (int)response.Http);
	}
}