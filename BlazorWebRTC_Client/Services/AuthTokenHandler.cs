using Microsoft.AspNetCore.Components;
using System.Net;
using System.Net.Http.Headers;

namespace BlazorWebRTC_Client.Services;

// GÖREVİ: HttpClient'ın gönderdiği HER isteğin arasına girmek.
//
// DelegatingHandler nedir? HttpClient ile API arasına konan bir "ara kontrol noktası".
// Her istek API'ye gitmeden önce buradan geçer, cevap da sayfaya dönmeden önce buradan geçer.
// Böylece "her isteğe token ekle" işini tek bir yerde yazmış oluyoruz.
// (API'deki middleware mantığının client tarafındaki karşılığı gibi düşünebilirsiniz.)
public class AuthTokenHandler(TokenStorage _tokenStorage, NavigationManager _navigation) : DelegatingHandler
{
    // İstek gönderilirken otomatik çağrılan metot
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // 1) localStorage'dan token'ı oku
        var token = await _tokenStorage.GetTokenAsync();

        // 2) Token varsa isteğin başlığına ekle → "Authorization: Bearer eyJ..."
        //    (Postman'de Auth sekmesinde yaptığımız şeyin aynısı)
        if (!string.IsNullOrEmpty(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // 3) İsteği asıl olarak API'ye gönder ve cevabı bekle
        var response = await base.SendAsync(request, cancellationToken);

        // 4) Token gönderdiğimiz halde API "401 Unauthorized" dediyse
        //    token geçersiz demektir (genelde süresi dolmuştur, bizde 15 dk).
        //    Token'ı silip kullanıcıyı giriş sayfasına gönderiyoruz.
        //    (Token göndermediysek, örn. login isteğinde, karışmıyoruz.)
        if (response.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrEmpty(token))
        {
            await _tokenStorage.RemoveTokenAsync();
            _navigation.NavigateTo("/login");
        }

        // 5) Cevabı isteği gönderen servise geri ver
        return response;
    }
}