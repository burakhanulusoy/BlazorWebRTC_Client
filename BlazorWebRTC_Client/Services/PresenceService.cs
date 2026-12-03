using BlazorWebRTC_Client.Models;
using BlazorWebRTC_Client.Services.Api;
using Microsoft.AspNetCore.SignalR.Client;

namespace BlazorWebRTC_Client.Services;

// GÖREVİ: Uygulamanın TEK hub bağlantısını yönetmek ve anlık olayları dağıtmak.
public class PresenceService(HttpClient _http, TokenStorage _tokenStorage, AuthApi _authApi) : IAsyncDisposable
{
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

    private readonly HashSet<Guid> _onlineFriendIds = new();

    // ---------- Olaylar ----------
    public event Action? Changed;
    public event Action<MessageItem>? MessageReceived;
    public event Action<Guid>? FriendTyping;
    public event Action<Guid, DateTime>? MessagesRead;

    // YENİ: Bağlantı oluşturuldu (henüz başlatılmadan önce).
    // CallService bunu dinleyip arama olaylarını aynı bağlantıya kaydediyor.
    public event Action<HubConnection>? ConnectionCreated;

    // YENİ: Bağlantı kapatıldı (çıkış yapıldı).
    // CallService bunu dinleyip devam eden aramayı temizliyor.
    public event Action? ConnectionStopped;

    public bool IsOnline(Guid userId) => _onlineFriendIds.Contains(userId);

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;

        _tokenStorage.TokenChanged += OnTokenChanged;
        await StartAsync();
    }

    private async void OnTokenChanged()
    {
        await StopAsync();
        await StartAsync();
    }

    private async Task StartAsync()
    {
        if (!await _authApi.IsLoggedInAsync())
            return;

        var hubUrl = new Uri(_http.BaseAddress!, "hubs/user");

        _connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, options =>
            {
                options.AccessTokenProvider = async () => await _tokenStorage.GetTokenAsync();
            })
            .WithAutomaticReconnect()
            .Build();

        // ---------- Çevrimiçi durumu ----------
        _connection.On<List<Guid>>(OnlineFriendsEvent, ids =>
        {
            _onlineFriendIds.Clear();
            _onlineFriendIds.UnionWith(ids);
            Changed?.Invoke();
        });

        _connection.On<Guid>(FriendOnlineEvent, id =>
        {
            _onlineFriendIds.Add(id);
            Changed?.Invoke();
        });

        _connection.On<Guid>(FriendOfflineEvent, id =>
        {
            _onlineFriendIds.Remove(id);
            Changed?.Invoke();
        });

        // ---------- Mesajlaşma ----------
        _connection.On<MessageItem>(MessageReceivedEvent, message => MessageReceived?.Invoke(message));
        _connection.On<Guid>(FriendTypingEvent, friendId => FriendTyping?.Invoke(friendId));
        _connection.On<Guid, DateTime>(MessagesReadEvent, (readerId, readAt) => MessagesRead?.Invoke(readerId, readAt));

        // YENİ: Diğer servisler (CallService) kendi olaylarını bu bağlantıya kaydetsin.
        // StartAsync'ten ÖNCE çağırıyoruz ki bağlanır bağlanmaz gelen olaylar kaçmasın.
        ConnectionCreated?.Invoke(_connection);

        try
        {
            await _connection.StartAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hub bağlantısı kurulamadı: {ex.Message}");
        }
    }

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
        }
    }

    private async Task StopAsync()
    {
        if (_connection is not null)
        {
            await _connection.DisposeAsync();
            _connection = null;

            ConnectionStopped?.Invoke();   // YENİ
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