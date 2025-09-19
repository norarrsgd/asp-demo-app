using Api.TaskManager.Models;

namespace Api.TaskManager.Interface;

public interface IAuthenticationService
{
	TokenResponse? Authenticate(TokenRequest request);
}