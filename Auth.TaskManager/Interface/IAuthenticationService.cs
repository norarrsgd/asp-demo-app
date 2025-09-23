namespace Api.TaskManager.Interface;

public interface IAuthenticationService
{
	Task<ServiceResponse<TokenResponse?>> Authenticate(TokenRequest request);
}