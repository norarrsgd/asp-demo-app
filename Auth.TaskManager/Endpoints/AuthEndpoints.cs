using Api.TaskManager.Interface;
using Api.TaskManager.Models;

namespace Api.TaskManager.Endpoints;

public static class AuthEndpoints
{
	public static void MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapPost("api/auth/token", GetToken).WithName(nameof(GetToken));
	}

	private static IResult GetToken(TokenRequest request, IAuthenticationService authenticationService)
	{
		if (string.IsNullOrWhiteSpace(request.ClientId) || string.IsNullOrWhiteSpace(request.ClientSecret))
		{
			return Results.BadRequest(new
			{
				error = "invalid_request",
				error_description = "Client ID and Client Secret are required"
			});
		}

		TokenResponse? tokenResponse = authenticationService.Authenticate(request);

		return tokenResponse == null ? Results.Unauthorized() : Results.Ok(tokenResponse);
	}
}