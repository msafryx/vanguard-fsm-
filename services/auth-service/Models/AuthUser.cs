namespace VanguardFSM.AuthService.Models;

public class AuthUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = "Worker";
    public string PasswordHash { get; set; } = string.Empty;
}
