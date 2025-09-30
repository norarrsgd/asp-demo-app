using System.Net;
using Auth.Api.Models;
using Auth.Api.Services.Interface;
using Models.User;
using Repository.User.Interface;

namespace Auth.Api.Services;

public class AuthenticationService(IOptions<JwtSettings> jwtSettings, IOptions<ClientCredentialsSettings> clientSettings, IUserRepository userRepo) : IAuthenticationService
{
	private readonly JwtSettings _jwtSettings = jwtSettings.Value;
	private readonly ClientCredentialsSettings _clientSettings = clientSettings.Value;

	async Task<ServiceResponse<TokenResponse?>> IAuthenticationService.Authenticate(TokenRequest request)
		=> request.GrantType switch
		{
			Constants.GrantTypes.ClientCredentials => _AuthenticateClientCredentials(request),
			Constants.GrantTypes.Password => await _AuthenticateUserCredentials(request),
			Constants.GrantTypes.RefreshToken => await _AuthenticateRefreshToken(request),
			_ => new() { Http = HttpStatusCode.BadRequest }
		};

	private ServiceResponse<TokenResponse?> _AuthenticateClientCredentials(TokenRequest request)
	{
		ClientCredential? clientCredential = _ValidateClientCredentials(request.ClientId, request.ClientSecret);
		if (clientCredential == null)
			return new() { Http = HttpStatusCode.Unauthorized };

		string token = _GenerateJwtToken(clientCredential.ClientId, null);
		string refreshToken = _GenerateRefreshToken(clientCredential.ClientId, null);

		return new()
		{
			Data = new()
			{
				AccessToken = token,
				TokenType = Constants.AuthType,
				ExpiresIn = _jwtSettings.ExpirationMinutes,
				Scope = "api",
				RefreshToken = refreshToken
			}
		};
	}

	private async Task<ServiceResponse<TokenResponse?>> _AuthenticateUserCredentials(TokenRequest request)
	{
		if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
			return new() { Http = HttpStatusCode.BadRequest };

		ClientCredential? clientCredential = _ValidateClientCredentials(request.ClientId, request.ClientSecret);
		if (clientCredential == null)
			return new() { Http = HttpStatusCode.Unauthorized };

		UserCredential? userCredential = await _ValidateUserCredentials(request.Username, request.Password);
		if (userCredential == null)
			return new() { Http = HttpStatusCode.Unauthorized };

		string token = _GenerateJwtToken(clientCredential.ClientId, userCredential);
		string refreshToken = _GenerateRefreshToken(clientCredential.ClientId, userCredential);

		return new()
		{
			Data = new()
			{
				AccessToken = token,
				TokenType = Constants.AuthType,
				ExpiresIn = _jwtSettings.ExpirationMinutes,
				Scope = "api",
				RefreshToken = refreshToken
			}
		};
	}

	private async Task<ServiceResponse<TokenResponse?>> _AuthenticateRefreshToken(TokenRequest request)
	{
		if (string.IsNullOrWhiteSpace(request.RefreshToken))
			return new() { Http = HttpStatusCode.BadRequest };

		// Validate client credentials
		ClientCredential? clientCredential = _ValidateClientCredentials(request.ClientId, request.ClientSecret);
		if (clientCredential == null)
			return new() { Http = HttpStatusCode.Unauthorized };

		// Validate and extract claims from refresh token
		ClaimsPrincipal? principal = _ValidateRefreshToken(request.RefreshToken);
		if (principal == null)
			return new() { Http = HttpStatusCode.Unauthorized };

		// Extract user information from the refresh token claims
		string? clientIdClaim = principal.FindFirst(Constants.Claims.ClientId)?.Value;
		string? userIdClaim = principal.FindFirst(Constants.Claims.UserId)?.Value;

		// Ensure the client ID matches
		if (clientIdClaim != request.ClientId)
			return new() { Http = HttpStatusCode.Unauthorized };

		// Generate new tokens
		UserCredential? userCredential = null;
		if (!string.IsNullOrWhiteSpace(userIdClaim))
		{
			UserAccount? userAccount = await userRepo.GetUserByIdAsync(userIdClaim);
			if (userAccount == null)
				return new() { Http = HttpStatusCode.Unauthorized };

			UserProfile? userProfile = await userRepo.GetProfileByUserIdAsync(userAccount.Id);
			if (userProfile == null)
				return new() { Http = HttpStatusCode.Unauthorized };

			userCredential = new()
			{
				UserId = userAccount.Id,
				Username = userAccount.Username,
				Email = userProfile.Email,
				Roles = [] // Notes: Add roles if applicable
			};
		}

		string newAccessToken = _GenerateJwtToken(clientCredential.ClientId, userCredential);
		string newRefreshToken = _GenerateRefreshToken(clientCredential.ClientId, userCredential);

		return new()
		{
			Data = new()
			{
				AccessToken = newAccessToken,
				TokenType = Constants.AuthType,
				ExpiresIn = _jwtSettings.ExpirationMinutes,
				Scope = "api",
				RefreshToken = newRefreshToken
			}
		};
	}

	private string _GenerateJwtToken(string clientId, UserCredential? user)
	{
		JwtSecurityTokenHandler tokenHandler = new();
		byte[] key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);

		List<Claim> claims =
		[
			new(Constants.Claims.ClientId, clientId),
			new(Constants.Claims.Scope, "api")
		];

		if (user != null)
		{
			// Add user-specific claims
			claims.AddRange([
				new(ClaimTypes.Name, user.Username),
				new(ClaimTypes.NameIdentifier, user.UserId),
				new(ClaimTypes.Email, user.Email),
				new(Constants.Claims.UserId, user.Username)
			]);

			// Add role claims
			claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
		}
		else
		{
			// For client credentials, use client_id as the name
			claims.Add(new(ClaimTypes.Name, clientId));
		}

		SecurityTokenDescriptor tokenDescriptor = new()
		{
			Subject = new(claims),
			Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
			Issuer = _jwtSettings.Issuer,
			Audience = _jwtSettings.Audience,
			SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
		};

		SecurityToken? token = tokenHandler.CreateToken(tokenDescriptor);
		return tokenHandler.WriteToken(token);
	}

	private string _GenerateRefreshToken(string clientId, UserCredential? user)
	{
		JwtSecurityTokenHandler tokenHandler = new();
		byte[] key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);

		List<Claim> claims =
		[
			new(Constants.Claims.ClientId, clientId),
			new(Constants.Claims.Scope, "api"),
			new(Constants.Claims.TokenType, Constants.GrantTypes.RefreshToken)
		];

		if (user != null)
		{
			// Add user-specific claims
			claims.AddRange([
				new(ClaimTypes.Name, user.Username),
				new(ClaimTypes.NameIdentifier, user.UserId),
				new(ClaimTypes.Email, user.Email),
				new(Constants.Claims.UserId, user.Username)
			]);

			// Add role claims
			claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
		}
		else
		{
			// For client credentials, use client_id as the name
			claims.Add(new(ClaimTypes.Name, clientId));
		}

		SecurityTokenDescriptor tokenDescriptor = new()
		{
			Subject = new(claims),
			Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.RefreshTokenExpirationMinutes),
			Issuer = _jwtSettings.Issuer,
			Audience = _jwtSettings.Audience,
			SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
		};

		SecurityToken? token = tokenHandler.CreateToken(tokenDescriptor);
		return tokenHandler.WriteToken(token);
	}

	private ClientCredential? _ValidateClientCredentials(string clientId, string clientSecret)
	{
		if (string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
			return null;

		return _clientSettings.ValidClients.FirstOrDefault(c => c.ClientId == clientId && c.ClientSecret == clientSecret);
	}

	private async Task<UserCredential?> _ValidateUserCredentials(string username, string password)
	{
		UserAccount? userAccount = await userRepo.GetUserByUsernameAsync(username);
		if (userAccount == null)
			return null;

		string salt = string.Join(string.Empty, username.Reverse());
		string hashedPassword = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{password}{salt}"));

		if (!(userAccount.Password).Equals(hashedPassword))
			return null;

		UserProfile? profile = await userRepo.GetProfileByUserIdAsync(userAccount.Id);
		if (profile == null)
			return null;

		return new()
		{
			UserId = userAccount.Id,
			Username = userAccount.Username,
			Email = profile.Email,
			Roles = [] // Notes: Add roles if applicable
		};
	}

	private ClaimsPrincipal? _ValidateRefreshToken(string refreshToken)
	{
		try
		{
			JwtSecurityTokenHandler tokenHandler = new();
			byte[] key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);

			TokenValidationParameters validationParameters = new()
			{
				ValidateIssuerSigningKey = true,
				IssuerSigningKey = new SymmetricSecurityKey(key),
				ValidateIssuer = true,
				ValidIssuer = _jwtSettings.Issuer,
				ValidateAudience = true,
				ValidAudience = _jwtSettings.Audience,
				ValidateLifetime = true,
				ClockSkew = TimeSpan.Zero
			};

			ClaimsPrincipal principal = tokenHandler.ValidateToken(refreshToken, validationParameters, out SecurityToken validatedToken);

			// Check if still valid
			if (validatedToken.ValidTo < DateTime.UtcNow)
				return null;

			// Ensure this is actually a refresh token
			string? tokenTypeClaim = principal.FindFirst(Constants.Claims.TokenType)?.Value;
			return tokenTypeClaim != Constants.GrantTypes.RefreshToken ? null : principal;
		}
		catch
		{
			return null;
		}
	}
}