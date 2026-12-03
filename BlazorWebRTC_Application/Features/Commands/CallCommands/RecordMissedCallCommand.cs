using MediatR;

namespace BlazorWebRTC_Application.Features.Commands.CallCommands;

// "Arayan, aranana ulaşamadı" → sohbete mesaj olarak kaydet.
// Kullanıcılar token'dan değil parametre olarak geliyor, çünkü bunu kullanıcı değil HUB çağırıyor.
// (Ör. arayan internetten düştüğünde ortada bir HTTP isteği yok.)
public record RecordMissedCallCommand(Guid CallerId, Guid CalleeId) : IRequest;

public static class CallMessages
{
    public const string MissedCall = "📞 Cevapsız görüntülü arama";
}