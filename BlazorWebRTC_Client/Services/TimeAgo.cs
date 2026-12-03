namespace BlazorWebRTC_Client.Services;

public static class TimeAgo
{
    // "az önce", "5 dk önce", "2 saat önce", "3 gün önce" (istekler sayfasında kullanılıyor)
    public static string From(DateTime utcTime)
    {
        var diff = DateTime.UtcNow - utcTime.ToUniversalTime();

        if (diff.TotalMinutes < 1) return "az önce";
        if (diff.TotalHours < 1) return $"{(int)diff.TotalMinutes} dk önce";
        if (diff.TotalDays < 1) return $"{(int)diff.TotalHours} saat önce";
        if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} gün önce";

        return utcTime.ToLocalTime().ToString("dd.MM.yyyy");
    }

    // YENİ: Sohbet listesi formatı (WhatsApp gibi)
    //   bugün → "14:32"   dün → "Dün"   daha eski → "28.11.2026"
    public static string ChatTime(DateTime utcTime)
    {
        var local = utcTime.ToLocalTime();
        var today = DateTime.Now.Date;

        if (local.Date == today) return local.ToString("HH:mm");
        if (local.Date == today.AddDays(-1)) return "Dün";

        return local.ToString("dd.MM.yyyy");
    }
}