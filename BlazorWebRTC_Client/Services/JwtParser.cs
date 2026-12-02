using BlazorWebRTC_Client.Models;
using System.Text;
using System.Text.Json;

namespace BlazorWebRTC_Client.Services;

// GÖREVİ: JWT token'ın içindeki kullanıcı bilgilerini okumak.
//
// JWT üç parçadan oluşur ve noktalarla ayrılır:  HEADER.PAYLOAD.İMZA
// Ortadaki PAYLOAD kısmı, Base64 ile kodlanmış bir JSON'dur ve claim'leri içerir:
//   { "sub": "...", "unique_name": "Burak", "FullName": "...", "exp": 1733...}
// Bu kısım ŞİFRELİ DEĞİLDİR, sadece kodlanmıştır. Herkes okuyabilir.
// (Değiştirilemez, çünkü imza bozulur. Ama okunabilir.)
// Bu yüzden token'a asla gizli bilgi (şifre vb.) konmaz.
//
// Burada imzayı DOĞRULAMIYORUZ, sadece okuyoruz. Doğrulama API'nin işi.
// Client'ın amacı sadece ekranda isim/resim göstermek.
public static class JwtParser
{
    public static CurrentUser? ParseUser(string token)
    {
        try
        {
            // 1) Token'ı noktalardan böl, ortadaki payload'u al
            var parts = token.Split('.');
            if (parts.Length != 3)
                return null;

            // 2) Base64Url → normal Base64'e çevir
            //    (JWT'de '+' yerine '-', '/' yerine '_' kullanılır ve sondaki '=' dolgular silinir)
            var payload = parts[1].Replace('-', '+').Replace('_', '/');
            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            // 3) Base64 → JSON metni
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));

            // 4) JSON'dan ihtiyacımız olan claim'leri oku
            using var document = JsonDocument.Parse(json);
            var root = document.RootElement;

            // JwtService'te eklediğimiz claim isimleri
            var id = root.GetProperty("sub").GetString();
            var userName = root.GetProperty("unique_name").GetString();
            var fullName = root.TryGetProperty("FullName", out var fn) ? fn.GetString() : null;
            var profileUrl = root.TryGetProperty("ProfileUrl", out var pu) ? pu.GetString() : null;

            // "exp": son kullanma zamanı, 1970'ten bu yana geçen saniye cinsinden (Unix time)
            var exp = root.GetProperty("exp").GetInt64();
            var expiresAt = DateTimeOffset.FromUnixTimeSeconds(exp).UtcDateTime;

            return new CurrentUser(
                Guid.Parse(id!),
                userName ?? string.Empty,
                fullName ?? userName ?? string.Empty,
                string.IsNullOrEmpty(profileUrl) ? null : profileUrl,
                expiresAt);
        }
        catch
        {
            // Token bozuksa ya da beklenen claim'ler yoksa null dön
            return null;
        }
    }
}