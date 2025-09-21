namespace Api.TaskManager.Models;

public struct Constants
{
	public const string AuthType = "Bearer";
	
	public struct GrantTypes
	{
		public const string ClientCredentials = "client_credentials";
		
		public const string Password = "password";
		
		public const string RefreshToken = "refresh_token";
	}

	public struct Claims
	{
		public const string ClientId = "client_id";
		
		public const string UserId = "user_id";
		
		public const string Scope = "scope";
		
		public const string TokenType = "token_type";
	}
}