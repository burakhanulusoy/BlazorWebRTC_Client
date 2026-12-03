namespace BlazorWebRTC_Application.Features.Results.MessageResults;

public record MessageResult(
    Guid Id,
    Guid SenderUserId,
    string Content,
    DateTime SentAt,
    DateTime? ReadAt);   // YENİ: null → okunmadı (✓), dolu → okundu (✓✓)