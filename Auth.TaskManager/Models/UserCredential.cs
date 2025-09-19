namespace Api.TaskManager.Models;

public class UserCredential
{
    public string Username { get; set; } = string.Empty;
    
    public string Password { get; set; } = string.Empty;
    
    public string UserId { get; set; } = string.Empty;
    
    public string Email { get; set; } = string.Empty;
    
    public List<string> Roles { get; set; } = [];
}
