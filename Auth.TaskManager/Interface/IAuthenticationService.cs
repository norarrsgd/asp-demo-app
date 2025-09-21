namespace Api.TaskManager.Interface;

public interface IAuthenticationService
{
	Task<TokenResponse?> Authenticate(TokenRequest request);
}