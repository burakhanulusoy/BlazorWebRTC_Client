using Microsoft.JSInterop;

namespace BlazorWebRTC_Client.Services;

public class TokenStorage(IJSRuntime _jsRuntime)
{
    private const string TokenKey = "auth_token";

    // YENİ: Token kaydedildiğinde ya da silindiğinde tetiklenen olay.
    // Header gibi bileşenler buna abone olur ve "giriş/çıkış oldu" bilgisini alır.
    public event Action? TokenChanged;

    public ValueTask<string?> GetTokenAsync() =>
        _jsRuntime.InvokeAsync<string?>("localStorage.getItem", TokenKey);

    public async ValueTask SetTokenAsync(string token)
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", TokenKey, token);
        TokenChanged?.Invoke();   // abonelere haber ver: giriş yapıldı
    }

    public async ValueTask RemoveTokenAsync()
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", TokenKey);
        TokenChanged?.Invoke();   // abonelere haber ver: çıkış yapıldı
    }
}