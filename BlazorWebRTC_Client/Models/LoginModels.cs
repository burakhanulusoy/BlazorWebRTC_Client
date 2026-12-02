namespace BlazorWebRTC_Client.Models;

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public record LoginResult(string Token, DateTime ExpiresAt);