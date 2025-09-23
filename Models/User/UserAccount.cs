using System.Text;

namespace Models.User;

public record UserAccount : BaseEntity
{
	public string Username { get; init; } = string.Empty;

	public string Password { get; init; } = string.Empty;

	public string? HashedPassword
	{
		get
		{
			if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
				return null;
			
			string salt = string.Join(string.Empty, Username.Reverse());
			string password = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{Password}{salt}"));
			
			return password;
		}
	}
}