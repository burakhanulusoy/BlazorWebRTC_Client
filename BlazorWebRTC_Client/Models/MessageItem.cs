namespace BlazorWebRTC_Client.Models;

// API'deki MessageResult'ın client karşılığı
public record MessageItem(
    Guid Id,
    Guid SenderUserId,
    string Content,
    DateTime SentAt,
    DateTime? ReadAt);   // YENİ: null → okunmadı (✓), dolu → okundu (✓✓)