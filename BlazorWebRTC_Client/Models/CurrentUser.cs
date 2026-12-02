namespace BlazorWebRTC_Client.Models;

// Giriş yapmış kullanıcının token'dan okunan bilgileri
public record CurrentUser(
    Guid Id,
    string UserName,
    string FullName,
    string? ProfileUrl,
    DateTime ExpiresAt);   // token'ın son kullanma zamanı (UTC)