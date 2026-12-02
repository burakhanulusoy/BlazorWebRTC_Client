namespace BlazorWebRTC_Client.Services;

// GÖREVİ: Bir zamanı "az önce", "5 dk önce", "2 gün önce" gibi okunabilir yazıya çevirmek.
// API zamanları UTC olarak gönderiyor, karşılaştırmayı da UTC ile yapıyoruz.
// Böylece kullanıcının saat dilimi sonucu etkilemiyor.
public static class TimeAgo
{
    public static string From(DateTime utcTime)
    {
        var diff = DateTime.UtcNow - utcTime.ToUniversalTime();

        if (diff.TotalMinutes < 1) return "az önce";
        if (diff.TotalHours < 1) return $"{(int)diff.TotalMinutes} dk önce";
        if (diff.TotalDays < 1) return $"{(int)diff.TotalHours} saat önce";
        if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} gün önce";

        // 1 haftadan eskiyse tarih göster (kullanıcının yerel saatine çevirerek)
        return utcTime.ToLocalTime().ToString("dd.MM.yyyy");
    }
}