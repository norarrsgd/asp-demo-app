using Auth.Api.Models;

namespace Auth.Api.Services.Interface;

public interface IAuthenticationService
{
	Task<ServiceResponse<TokenResponse?>> Authenticate(TokenRequest request);
}