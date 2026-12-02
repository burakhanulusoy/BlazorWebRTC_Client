namespace BlazorWebRTC_Client.Models;

// Kayıt formundaki alanlar.
// İsimler API'deki RegisterUserCommand ile aynı. Form-data'da alan adları birebir eşleşmeli.
public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}