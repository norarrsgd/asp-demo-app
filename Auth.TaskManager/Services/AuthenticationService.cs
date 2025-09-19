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
	{
		if (request.GrantType != "client_credentials")
		{
			return null;
		}

		if (!_ValidateClientCredentials(request.ClientId, request.ClientSecret))
		{
			return null;
		}

		string token = _GenerateJwtToken(request.ClientId);

		return new()
		{
			AccessToken = token,
			TokenType = "Bearer",
			ExpiresIn = _jwtSettings.ExpirationMinutes * 60,
			Scope = "api"
		};
	}

	bool IAuthenticationService.ValidateClientCredentials(string clientId, string clientSecret) => _ValidateClientCredentials(clientId, clientSecret);

	private bool _ValidateClientCredentials(string clientId, string clientSecret)
	{
		ClientCredential? client = _clientSettings.ValidClients
			.FirstOrDefault(c => c.ClientId == clientId && c.ClientSecret == clientSecret);

		return client != null;
	}

	private string _GenerateJwtToken(string clientId)
	{
		JwtSecurityTokenHandler tokenHandler = new();
		byte[] key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);

		SecurityTokenDescriptor tokenDescriptor = new()
		{
			Subject = new([
				new(ClaimTypes.Name, clientId),
				new("client_id", clientId),
				new("scope", "api")
			]),
			Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
			Issuer = _jwtSettings.Issuer,
			Audience = _jwtSettings.Audience,
			SigningCredentials = new(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
		};

		SecurityToken? token = tokenHandler.CreateToken(tokenDescriptor);
		return tokenHandler.WriteToken(token);
	}
}