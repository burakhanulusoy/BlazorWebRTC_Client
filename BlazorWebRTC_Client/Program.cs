using BlazorWebRTC_Client;
using BlazorWebRTC_Client.Services;
using BlazorWebRTC_Client.Services.Api;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// App bileşenini index.html'deki <div id="app"> içine yerleştir
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API adresini wwwroot/appsettings.json'dan oku, yoksa uygulama net bir hatayla dursun
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("ApiBaseUrl ayarı bulunamadı (wwwroot/appsettings.json).");

// Token deposu
builder.Services.AddScoped<TokenStorage>();

// HttpClient'ı AuthTokenHandler ile birlikte oluşturuyoruz.
// Zincir: HttpClient → AuthTokenHandler (token ekler) → HttpClientHandler (isteği gerçekten gönderir) → API
builder.Services.AddScoped(sp =>
{
    var handler = new AuthTokenHandler(
        sp.GetRequiredService<TokenStorage>(),
        sp.GetRequiredService<NavigationManager>())
    {
        InnerHandler = new HttpClientHandler()   // zincirin son halkası: isteği ağ üzerinden gönderen asıl parça
    };

    return new HttpClient(handler) { BaseAddress = new Uri(apiBaseUrl) };
});

// API servisleri (sayfalarda @inject ile kullanacağız)
builder.Services.AddScoped<AuthApi>();
builder.Services.AddScoped<UserApi>();
builder.Services.AddScoped<FriendRequestApi>();
builder.Services.AddScoped<FriendApi>();


await builder.Build().RunAsync();