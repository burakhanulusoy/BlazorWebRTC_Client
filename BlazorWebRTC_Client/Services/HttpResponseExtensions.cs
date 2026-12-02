using BlazorWebRTC_Client.Models;
using System.Net.Http.Json;

namespace BlazorWebRTC_Client.Services;

// GÖREVİ: API'den gelen cevabı güvenli bir şekilde BaseResult'a çevirmek.
//
// Neden gerekli? API normalde her zaman BaseResult formatında cevap veriyor.
// Ama bazı durumlarda body boş ya da farklı gelebilir:
//   - Olmayan bir adrese istek → 404 (body yok)
//   - API kapalı ya da çökmüş → bozuk cevap
// Böyle bir durumda ReadFromJsonAsync exception fırlatır ve sayfa çöker.
// Bu metot o durumları yakalayıp düzgün bir hata sonucuna çeviriyor.
//
// "this HttpResponseMessage response" → extension method.
// Böylece response.ReadBaseResultAsync<T>() şeklinde, sanki HttpResponseMessage'ın
// kendi metoduymuş gibi çağırabiliyoruz.
public static class HttpResponseExtensions
{
    public static async Task<BaseResult<T>> ReadBaseResultAsync<T>(this HttpResponseMessage response)
    {
        try
        {
            // Normal durum: JSON'u BaseResult<T>'ye çevir
            return await response.Content.ReadFromJsonAsync<BaseResult<T>>()
                   ?? BaseResult<T>.Fail("Sunucudan boş cevap geldi.");
        }
        catch
        {
            // JSON okunamadı → sayfayı çökertmek yerine hata sonucu dön
            return BaseResult<T>.Fail($"Beklenmeyen bir cevap alındı ({(int)response.StatusCode}).");
        }
    }
}