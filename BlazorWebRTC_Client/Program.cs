using BlazorWebRTC_Client;
using BlazorWebRTC_Client.Services;
using BlazorWebRTC_Client.Services.Api;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl ayarı bulunamadı (wwwroot/appsettings.json).");

// Token deposu
builder.Services.AddScoped<TokenStorage>();

// HttpClient → AuthTokenHandler (token ekler, 401'de çıkış yaptırır) → API
builder.Services.AddScoped(sp =>
{
    var handler = new AuthTokenHandler(
        sp.GetRequiredService<TokenStorage>(),
        sp.GetRequiredService<NavigationManager>())
    {
        InnerHandler = new HttpClientHandler()
    };

    return new HttpClient(handler) { BaseAddress = new Uri(apiBaseUrl) };
});

// API servisleri
builder.Services.AddScoped<AuthApi>();
builder.Services.AddScoped<UserApi>();
builder.Services.AddScoped<FriendRequestApi>();
builder.Services.AddScoped<FriendApi>();
builder.Services.AddScoped<MessageApi>();

// Anlık işler (SignalR), bildirimler ve görüntülü arama
builder.Services.AddScoped<PresenceService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<WebRtcInterop>();
builder.Services.AddScoped<CallService>();   // YENİ

await builder.Build().RunAsync();