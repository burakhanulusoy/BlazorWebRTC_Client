using BlazorWebRTC_Client.Models;
using BlazorWebRTC_Client.Services.Api;
using Microsoft.JSInterop;

namespace BlazorWebRTC_Client.Services;

// Ekranda gösterilecek bir bildirim kutusu
public record ToastItem(Guid Id, Guid SenderUserId, string SenderName, string? SenderProfileUrl, string Preview);

// GÖREVİ: Yeni mesaj bildirimlerini yönetmek.
//   - Toplam okunmamış mesaj sayısı (header rozeti + sekme başlığı)
//   - Bildirim kutuları (sağ alt köşe)
//   - Bildirim sesi
//
// PresenceService "mesaj geldi" der, bu servis "kullanıcıya nasıl haber vereyim" kısmını yapar.
// Böylece her servisin tek bir görevi oluyor.
public class NotificationService(
    PresenceService _presenceService,
    MessageApi _messageApi,
    FriendApi _friendApi,
    AuthApi _authApi,
    TokenStorage _tokenStorage,
    IJSRuntime _js) : IDisposable
{
    private const string AppTitle = "Friendship App";
    private const int MaxToasts = 3;            // aynı anda en fazla 3 bildirim kutusu
    private const int ToastDurationMs = 5000;   // 5 saniye sonra kapanır

    private bool _initialized;

    // Bildirimde gönderenin adını ve resmini göstermek için arkadaş bilgileri (bir kere yüklenir)
    private readonly Dictionary<Guid, FriendItem> _friendCache = new();

    // Toplam okunmamış mesaj sayısı
    public int UnreadCount { get; private set; }

    // Şu an hangi arkadaşla sohbet ekranı açık? (Chat sayfası ayarlar)
    // O kişiden gelen mesaj için bildirim gösterilmez.
    public Guid? ActiveChatFriendId { get; set; }

    // Ekrandaki bildirim kutuları
    public List<ToastItem> Toasts { get; } = new();

    // Sayı ya da bildirimler değişince tetiklenir (Header ve ToastContainer dinler)
    public event Action? Changed;

    // ---------- BAŞLATMA (MainLayout'tan bir kez) ----------
    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _initialized = true;

        _presenceService.MessageReceived += OnMessageReceived;
        _tokenStorage.TokenChanged += OnTokenChanged;

        // Uygulama açılınca okunmamış sayısını API'den al
        await RefreshUnreadAsync();
    }

    // Giriş/çıkış olunca her şeyi sıfırla ve tazele
    private async void OnTokenChanged()
    {
        _friendCache.Clear();
        Toasts.Clear();
        await RefreshUnreadAsync();
    }

    // ---------- OKUNMAMIŞ SAYISINI API'DEN TAZELE ----------
    // Chat sayfası mesajları okuduktan sonra da çağırır (rozet düşsün diye)
    public async Task RefreshUnreadAsync()
    {
        if (await _authApi.IsLoggedInAsync())
        {
            var result = await _messageApi.GetConversationsAsync();
            UnreadCount = result.Data?.Sum(c => c.UnreadCount) ?? 0;
        }
        else
        {
            UnreadCount = 0;
        }

        await UpdateTitleAsync();
        Changed?.Invoke();
    }

    // ---------- YENİ MESAJ GELDİ ----------
    private async void OnMessageReceived(MessageItem message)
    {
        // O kişiyle sohbet zaten açıksa: bildirim yok, sayaç artmaz (Chat sayfası "okundu" yapacak)
        if (message.SenderUserId == ActiveChatFriendId)
            return;

        UnreadCount++;

        // Gönderenin adı ve resmi
        var sender = await GetFriendAsync(message.SenderUserId);

        var toast = new ToastItem(
            Guid.NewGuid(),
            message.SenderUserId,
            sender?.FullName ?? "Yeni mesaj",
            sender?.ProfileUrl,
            ShortPreview(message.Content));

        Toasts.Add(toast);
        if (Toasts.Count > MaxToasts)
            Toasts.RemoveAt(0);          // en eskisini kaldır

        await PlaySoundAsync();
        await UpdateTitleAsync();
        Changed?.Invoke();

        // 5 saniye sonra kendiliğinden kapansın
        // "_ =": sonucunu beklemiyoruz, arka planda çalışsın
        _ = DismissLaterAsync(toast.Id);
    }

    // Bildirim kutusunu kapat (X'e basınca ya da süre dolunca)
    public void Dismiss(Guid toastId)
    {
        if (Toasts.RemoveAll(t => t.Id == toastId) > 0)
            Changed?.Invoke();
    }

    private async Task DismissLaterAsync(Guid toastId)
    {
        await Task.Delay(ToastDurationMs);
        Dismiss(toastId);
    }

    // ---------- YARDIMCILAR ----------

    // Arkadaş bilgisini önce önbellekten al, yoksa listeyi API'den yükle
    private async Task<FriendItem?> GetFriendAsync(Guid userId)
    {
        if (_friendCache.TryGetValue(userId, out var cached))
            return cached;

        var result = await _friendApi.GetFriendsAsync();
        foreach (var friend in result.Data ?? new())
            _friendCache[friend.FriendUserId] = friend;

        return _friendCache.GetValueOrDefault(userId);
    }

    // Uzun mesajları bildirimde kısalt
    private static string ShortPreview(string content) =>
        content.Length > 60 ? content[..60] + "…" : content;

    // index.html'deki JS fonksiyonu: kısa "ding-dong" sesi
    private async Task PlaySoundAsync()
    {
        try { await _js.InvokeVoidAsync("playNotificationSound"); }
        catch { /* ses çalınamazsa önemli değil */ }
    }

    // Sekme başlığı: "(3) Friendship App"
    private async Task UpdateTitleAsync()
    {
        var title = UnreadCount > 0 ? $"({UnreadCount}) {AppTitle}" : AppTitle;
        try { await _js.InvokeVoidAsync("setDocumentTitle", title); }
        catch { }
    }

    public void Dispose()
    {
        _presenceService.MessageReceived -= OnMessageReceived;
        _tokenStorage.TokenChanged -= OnTokenChanged;
    }
}