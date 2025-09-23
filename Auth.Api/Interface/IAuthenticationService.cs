using Auth.Api.Models;

namespace Auth.Api.Interface;

public interface IAuthenticationService
{
	Task<ServiceResponse<TokenResponse?>> Authenticate(TokenRequest request);
}