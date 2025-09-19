using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api.TaskManager.Interface;
using Api.TaskManager.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Api.TaskManager.Services;

public class AuthenticationService(IOptions<JwtSettings> jwtSettings, IOptions<ClientCredentialsSettings> clientSettings) : IAuthenticationService
{
	private readonly JwtSettings _jwtSettings = jwtSettings.Value;
	private readonly ClientCredentialsSettings _clientSettings = clientSettings.Value;

	TokenResponse? IAuthenticationService.Authenticate(TokenRequest request)
		=> request.GrantType switch
		{
			Constants.GrantTypes.ClientCredentials => _AuthenticateClientCredentials(request),
			Constants.GrantTypes.Password => _AuthenticateUserCredentials(request),
			_ => null
		};

	private TokenResponse? _AuthenticateClientCredentials(TokenRequest request)
	{
		ClientCredential? clientCredential = _ValidateClientCredentials(request.ClientId, request.ClientSecret);
		if (clientCredential == null)
			return null;

		string token = _GenerateJwtToken(clientCredential.ClientId, null);

		return new()
		{
			AccessToken = token,
			TokenType = Constants.TokenType,
			ExpiresIn = _jwtSettings.ExpirationMinutes * 60,
			Scope = "api"
		};
	}

	private TokenResponse? _AuthenticateUserCredentials(TokenRequest request)
	{
		if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
			return null;
		
		ClientCredential? clientCredential = _ValidateClientCredentials(request.ClientId, request.ClientSecret);
		if (clientCredential == null)
			return null;
		
		UserCredential? userCredential = _ValidateUserCredentials(request.Username, request.Password);
		if (userCredential == null)
			return null;

		string token = _GenerateJwtToken(clientCredential.ClientId, userCredential);

		return new()
		{
			AccessToken = token,
			TokenType = Constants.TokenType,
			ExpiresIn = _jwtSettings.ExpirationMinutes * 60,
			Scope = "api"
		};
	}

	private ClientCredential? _ValidateClientCredentials(string clientId, string clientSecret)
		=> _clientSettings.ValidClients.FirstOrDefault(c => c.ClientId == clientId && c.ClientSecret == clientSecret);

	private UserCredential? _ValidateUserCredentials(string username, string password)
	{
		// TODO: Implement checking a persistent user store with hashed passwords
		return null;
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
}