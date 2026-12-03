using BlazorWebRTC_Client.Models;
using BlazorWebRTC_Client.Services.Api;
using Microsoft.AspNetCore.SignalR.Client;

namespace BlazorWebRTC_Client.Services;

// GÖREVİ: Uygulamanın TEK hub bağlantısını yönetmek ve anlık olayları sayfalara dağıtmak.
//   - Çevrimiçi / çevrimdışı arkadaşlar
//   - Yeni mesaj geldi
//   - Arkadaş yazıyor
//   - Mesajlarım okundu
public class PresenceService(HttpClient _http, TokenStorage _tokenStorage, AuthApi _authApi) : IAsyncDisposable
{
    // ---------- Backend'deki UserHub ile AYNI isimler ----------
    // HUB → CLIENT olayları
    private const string FriendOnlineEvent = "FriendOnline";
    private const string FriendOfflineEvent = "FriendOffline";
    private const string OnlineFriendsEvent = "OnlineFriends";
    private const string MessageReceivedEvent = "MessageReceived";
    private const string FriendTypingEvent = "FriendTyping";
    private const string MessagesReadEvent = "MessagesRead";
    // CLIENT → HUB metodu
    private const string TypingMethod = "Typing";

    private HubConnection? _connection;
    private bool _initialized;

    // Şu an çevrimiçi olan arkadaşların Id'leri
    private readonly HashSet<Guid> _onlineFriendIds = new();

    // ---------- Sayfaların abone olacağı olaylar ----------

    // Çevrimiçi durumu değişti
    public event Action? Changed;

    // Yeni mesaj geldi
    public event Action<MessageItem>? MessageReceived;

    // Bir arkadaş yazıyor (arkadaşın Id'si)
    public event Action<Guid>? FriendTyping;

    // YENİ: Gönderdiğim mesajlar okundu (okuyan arkadaşın Id'si, okunma zamanı)
    public event Action<Guid, DateTime>? MessagesRead;

    // "Bu kişi çevrimiçi mi?"
    public bool IsOnline(Guid userId) => _onlineFriendIds.Contains(userId);

    // ---------- BAŞLATMA (MainLayout'tan bir kez çağrılır) ----------
    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;

        // Giriş/çıkış olunca bağlantıyı aç/kapat
        _tokenStorage.TokenChanged += OnTokenChanged;

        // Zaten giriş yapılmışsa hemen bağlan
        await StartAsync();
    }

    // Token değişti → eski bağlantıyı kapat, giriş yapılmışsa yenisini aç
    private async void OnTokenChanged()
    {
        await StopAsync();
        await StartAsync();
    }

    // ---------- BAĞLAN ----------
    private async Task StartAsync()
    {
        if (!await _authApi.IsLoggedInAsync())
            return;

        // Hub adresi: API adresi + "hubs/user"
        var hubUrl = new Uri(_http.BaseAddress!, "hubs/user");

        _connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                // Token'ı her bağlanma denemesinde localStorage'dan oku
                // (SignalR bunu adrese ?access_token=... olarak ekler)
                options.AccessTokenProvider = async () => await _tokenStorage.GetTokenAsync();
            })
            .WithAutomaticReconnect()   // bağlantı koparsa kendisi yeniden dener
            .Build();

        // ---------- Hub'dan gelen olayları dinle ----------

        // Bağlanınca: şu an çevrimiçi olan arkadaşlar
        _connection.On<List<Guid>>(OnlineFriendsEvent, ids =>
        {
            _onlineFriendIds.Clear();
            _onlineFriendIds.UnionWith(ids);
            Changed?.Invoke();
        });

        // Bir arkadaş çevrimiçi oldu
        _connection.On<Guid>(FriendOnlineEvent, id =>
        {
            _onlineFriendIds.Add(id);
            Changed?.Invoke();
        });

        // Bir arkadaş çevrimdışı oldu
        _connection.On<Guid>(FriendOfflineEvent, id =>
        {
            _onlineFriendIds.Remove(id);
            Changed?.Invoke();
        });

        // Yeni mesaj geldi
        _connection.On<MessageItem>(MessageReceivedEvent, message => MessageReceived?.Invoke(message));

        // Arkadaş yazıyor
        _connection.On<Guid>(FriendTypingEvent, friendId => FriendTyping?.Invoke(friendId));

        // YENİ: Mesajlarım okundu (backend iki değer gönderiyor: okuyan kişi, okunma zamanı)
        _connection.On<Guid, DateTime>(MessagesReadEvent, (readerId, readAt) => MessagesRead?.Invoke(readerId, readAt));

        try
        {
            await _connection.StartAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hub bağlantısı kurulamadı: {ex.Message}");
        }
    }

    // ---------- CLIENT → HUB: "şu arkadaşıma yazıyorum" ----------
    public async Task SendTypingAsync(Guid friendUserId)
    {
        if (_connection?.State != HubConnectionState.Connected)
            return;

        try
        {
            await _connection.InvokeAsync(TypingMethod, friendUserId);
        }
        catch
        {
            // "Yazıyor" kritik değil, gönderilemezse önemli değil
        }
    }

    // ---------- BAĞLANTIYI KAPAT ----------
    private async Task StopAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;
        }

        _onlineFriendIds.Clear();
        Changed?.Invoke();
    }

    public async ValueTask DisposeAsync()
    {
        _tokenStorage.TokenChanged -= OnTokenChanged;
        await StopAsync();
    }
}