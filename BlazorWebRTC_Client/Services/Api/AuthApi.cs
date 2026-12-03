using BlazorWebRTC_Client.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Json;

namespace BlazorWebRTC_Client.Services.Api;

public class AuthApi(HttpClient _http, TokenStorage _tokenStorage)
{
    public async Task<BaseResult<LoginResult>> LoginAsync(LoginRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/users/login", request);
        var result = await response.ReadBaseResultAsync<LoginResult>();

        if (result.IsSuccessful)
            await _tokenStorage.SetTokenAsync(result.Data!.Token);

        return result;
    }

    public ValueTask LogoutAsync() => _tokenStorage.RemoveTokenAsync();

    // YENİ: Giriş yapan kullanıcının bilgileri (token yoksa ya da süresi dolmuşsa null)
    public async Task<CurrentUser?> GetCurrentUserAsync()
    {
        var token = await _tokenStorage.GetTokenAsync();
        if (string.IsNullOrEmpty(token))
            return null;

        var user = JwtParser.ParseUser(token);

        // Token okunamıyorsa ya da süresi dolmuşsa temizle → kullanıcı çıkış yapmış sayılır
        if (user is null || user.ExpiresAt <= DateTime.UtcNow)
        {
            await _tokenStorage.RemoveTokenAsync();
            return null;
        }

        return user;
    }

    // Artık sadece "token var mı?" diye değil, "geçerli mi?" diye de bakıyoruz
    public async Task<bool> IsLoggedInAsync() => await GetCurrentUserAsync() is not null;

    // Profil resmi için izin verdiğimiz en büyük boyut: 5 MB
    public const long MaxProfilePictureSize = 5 * 1024 * 1024;

    public async Task<BaseResult<Guid?>> RegisterAsync(RegisterRequest request, IBrowserFile? profilePicture)
    {
        // multipart/form-data: hem yazı alanlarını hem dosyayı tek istekte gönderebilen format.
        // Postman'de "form-data" seçip key/value girmenin kod karşılığı.
        using var content = new MultipartFormDataContent();

        // 1) Yazı alanları: (değer, alan adı). Alan adı API'deki property adıyla aynı olmalı.
        content.Add(new StringContent(request.Username), "Username");
        content.Add(new StringContent(request.FullName), "FullName");
        content.Add(new StringContent(request.Email), "Email");
        content.Add(new StringContent(request.PhoneNumber), "PhoneNumber");
        content.Add(new StringContent(request.Password), "Password");
        content.Add(new StringContent(request.ConfirmPassword), "ConfirmPassword");

        // 2) Dosya (seçildiyse)
        if (profilePicture is not null)
        {
            // Dosyayı akış (stream) olarak oku. maxAllowedSize'dan büyükse excveption fırlatır.
            var fileContent = new StreamContent(profilePicture.OpenReadStream(MaxProfilePictureSize));

            // Dosyanın türünü bildir (ör. image/png). API IFormFile.ContentType'ı buradan okur.
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(profilePicture.ContentType);

            // (içerik, alan adı, dosya adı) → API'de IFormFile? ProfilePicture'a bağlanır
            content.Add(fileContent, "ProfilePicture", profilePicture.Name);
        }

        var response = await _http.PostAsync("api/users/register", content);
        return await response.ReadBaseResultAsync<Guid?>();
    }


}