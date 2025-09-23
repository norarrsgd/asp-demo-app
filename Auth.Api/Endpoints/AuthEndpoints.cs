using Auth.Api.Models;
using Auth.Api.Services.Interface;

namespace Auth.Api.Endpoints;

public static class AuthEndpoints
{
	public static void MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
	{
		endpoints.MapPost("api/auth/token", GetToken)
			.WithName(nameof(GetToken))
			.AllowAnonymous();
		endpoints.MapGet("api/auth/validate", ValidateToken)
			.WithName(nameof(ValidateToken))
			.RequireAuthorization();
	}

	private static async Task<IResult> GetToken(TokenRequest request, IAuthenticationService authenticationService)
	{
		if (string.IsNullOrWhiteSpace(request.ClientId) || string.IsNullOrWhiteSpace(request.ClientSecret))
			return Results.BadRequest(new
			{
				error = "invalid_request",
				error_description = "Client ID and Client Secret are required"
			});

		ServiceResponse<TokenResponse?>? response = await authenticationService.Authenticate(request);
		return Results.Json(response.Data, statusCode: (int)response.Http);
	}

	private static IResult ValidateToken(IAuthenticationService authenticationService)
		=> Results.Ok(new
		{
			message = "Token is valid",
			timestamp = DateTime.UtcNow
		});
}