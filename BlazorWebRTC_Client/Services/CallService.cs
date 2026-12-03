using BlazorWebRTC_Client.Services.Api;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;

namespace BlazorWebRTC_Client.Services;

public enum CallState
{
    Idle,        // boşta
    Outgoing,    // ben arıyorum, karşıda çalıyor
    Incoming,    // beni arıyorlar, bende çalıyor
    Connecting,  // kabul edildi, bağlantı kuruluyor
    InCall       // görüşmede
}

// GÖREVİ: Görüntülü aramanın bütün akışını yönetmek.
public class CallService(PresenceService _presenceService,
                         WebRtcInterop _webRtc,
                         FriendApi _friendApi,
                         IJSRuntime _js)
{
    // ---------- CLIENT → HUB ----------
    private const string CallUserMethod = "CallUser";
    private const string AcceptCallMethod = "AcceptCall";
    private const string RejectCallMethod = "RejectCall";
    private const string EndCallMethod = "EndCall";
    private const string SendOfferMethod = "SendOffer";
    private const string SendAnswerMethod = "SendAnswer";
    private const string SendIceCandidateMethod = "SendIceCandidate";

    // ---------- HUB → CLIENT ----------
    private const string IncomingCallEvent = "IncomingCall";
    private const string CallAcceptedEvent = "CallAccepted";
    private const string CallRejectedEvent = "CallRejected";
    private const string CallEndedEvent = "CallEnded";
    private const string ReceiveOfferEvent = "ReceiveOffer";
    private const string ReceiveAnswerEvent = "ReceiveAnswer";
    private const string ReceiveIceCandidateEvent = "ReceiveIceCandidate";

    // ---------- CallUser dönüş değerleri ----------
    private const string CallRinging = "Ringing";
    private const string CallOffline = "Offline";
    private const string CallBusy = "Busy";
    private const string CallNotFriend = "NotFriend";

    private const int RingTimeoutSeconds = 30;

    private HubConnection? _connection;
    private bool _initialized;
    private CancellationTokenSource? _ringTimeout;

    // ---------- Ekranın kullanacağı bilgiler ----------
    public CallState State { get; private set; } = CallState.Idle;
    public Guid? PeerUserId { get; private set; }
    public string PeerName { get; private set; } = string.Empty;
    public string? PeerProfileUrl { get; private set; }
    public bool IsAudioEnabled { get; private set; } = true;
    public bool IsVideoEnabled { get; private set; } = true;
    public DateTime? CallStartedAt { get; private set; }
    public string? StatusMessage { get; private set; }

    // YENİ: Karşı tarafın görüntüsü dikey mi? (telefon dikey tutuluyorsa true)
    // Görüşme penceresi buna göre şekilleniyor.
    public bool IsRemotePortrait { get; private set; }

    public event Action? Changed;

    // =====================================================================
    // BAŞLATMA (MainLayout'tan, PresenceService'ten ÖNCE)
    // =====================================================================

    public void Initialize()
    {
        if (_initialized) return;
        _initialized = true;

        _presenceService.ConnectionCreated += OnConnectionCreated;
        _presenceService.ConnectionStopped += OnConnectionStopped;

        _webRtc.IceCandidateFound += OnLocalIceCandidateAsync;
        _webRtc.ConnectionStateChanged += OnPeerConnectionStateChanged;
        _webRtc.RemoteVideoResized += OnRemoteVideoResized;   // YENİ
    }

    private void OnConnectionCreated(HubConnection connection)
    {
        _connection = connection;

        connection.On<Guid>(IncomingCallEvent, OnIncomingCallAsync);
        connection.On<Guid>(CallAcceptedEvent, OnCallAcceptedAsync);
        connection.On<Guid>(CallRejectedEvent, OnCallRejectedAsync);
        connection.On<Guid>(CallEndedEvent, OnCallEndedAsync);
        connection.On<Guid, string>(ReceiveOfferEvent, OnReceiveOfferAsync);
        connection.On<Guid, string>(ReceiveAnswerEvent, OnReceiveAnswerAsync);
        connection.On<Guid, string>(ReceiveIceCandidateEvent, OnReceiveIceCandidateAsync);
    }

    private async void OnConnectionStopped()
    {
        _connection = null;
        if (State != CallState.Idle)
            await ResetAsync(null);
    }

    // =====================================================================
    // BEN ARIYORUM
    // =====================================================================

    public async Task StartCallAsync(Guid friendUserId, string friendName, string? friendProfileUrl)
    {
        if (State != CallState.Idle || _connection is null)
            return;

        SetPeer(friendUserId, friendName, friendProfileUrl);
        State = CallState.Outgoing;
        Notify();

        var mediaError = await _webRtc.StartLocalMediaAsync();
        if (mediaError is not null)
        {
            await ResetAsync(mediaError);
            return;
        }

        string result;
        try
        {
            result = await _connection.InvokeAsync<string>(CallUserMethod, friendUserId);
        }
        catch
        {
            await ResetAsync("Arama başlatılamadı. Bağlantınızı kontrol edin.");
            return;
        }

        switch (result)
        {
            case CallRinging:
                await StartToneAsync("outgoing");
                StartRingTimeout();
                break;
            case CallOffline:
                await ResetAsync($"{friendName} şu an çevrimdışı.");
                break;
            case CallBusy:
                await ResetAsync($"{friendName} şu an başka bir görüşmede.");
                break;
            case CallNotFriend:
                await ResetAsync("Sadece arkadaşlarınızı arayabilirsiniz.");
                break;
        }
    }

    private async Task OnCallAcceptedAsync(Guid calleeId)
    {
        if (State != CallState.Outgoing || calleeId != PeerUserId)
            return;

        CancelRingTimeout();
        await StopToneAsync();
        State = CallState.Connecting;
        Notify();

        await _webRtc.CreatePeerConnectionAsync();
        var offer = await _webRtc.CreateOfferAsync();
        await InvokeSafeAsync(SendOfferMethod, PeerUserId, offer);
    }

    private async Task OnReceiveAnswerAsync(Guid fromUserId, string answerJson)
    {
        if (fromUserId != PeerUserId) return;
        await _webRtc.HandleAnswerAsync(answerJson);
    }

    // =====================================================================
    // BENİ ARIYORLAR
    // =====================================================================

    private async Task OnIncomingCallAsync(Guid callerId)
    {
        if (State != CallState.Idle)
            return;

        var friends = await _friendApi.GetFriendsAsync();
        var caller = friends.Data?.FirstOrDefault(f => f.FriendUserId == callerId);

        SetPeer(callerId, caller?.FullName ?? "Bilinmeyen kişi", caller?.ProfileUrl);
        State = CallState.Incoming;
        Notify();

        await StartToneAsync("incoming");
    }

    public async Task AcceptAsync()
    {
        if (State != CallState.Incoming || PeerUserId is null)
            return;

        await StopToneAsync();
        State = CallState.Connecting;
        Notify();

        var mediaError = await _webRtc.StartLocalMediaAsync();
        if (mediaError is not null)
        {
            await InvokeSafeAsync(RejectCallMethod, PeerUserId);
            await ResetAsync(mediaError);
            return;
        }

        // Önce bağlantıyı hazırla, SONRA kabul et (arayan hemen offer gönderecek)
        await _webRtc.CreatePeerConnectionAsync();
        await InvokeSafeAsync(AcceptCallMethod, PeerUserId);
    }

    public async Task RejectAsync()
    {
        if (State != CallState.Incoming || PeerUserId is null)
            return;

        await InvokeSafeAsync(RejectCallMethod, PeerUserId);
        await ResetAsync(null);
    }

    private async Task OnReceiveOfferAsync(Guid fromUserId, string offerJson)
    {
        if (fromUserId != PeerUserId) return;

        var answer = await _webRtc.HandleOfferAsync(offerJson);
        await InvokeSafeAsync(SendAnswerMethod, PeerUserId, answer);
    }

    // =====================================================================
    // İKİ TARAF İÇİN ORTAK
    // =====================================================================

    private async Task OnLocalIceCandidateAsync(string candidateJson)
    {
        if (PeerUserId is null) return;
        await InvokeSafeAsync(SendIceCandidateMethod, PeerUserId, candidateJson);
    }

    private async Task OnReceiveIceCandidateAsync(Guid fromUserId, string candidateJson)
    {
        if (fromUserId != PeerUserId) return;
        await _webRtc.AddIceCandidateAsync(candidateJson);
    }

    private async void OnPeerConnectionStateChanged(string connectionState)
    {
        switch (connectionState)
        {
            case "connected":
                State = CallState.InCall;
                CallStartedAt ??= DateTime.UtcNow;
                Notify();
                break;

            case "failed":
                await HangUpAsync("Bağlantı koptu.");
                break;
        }
    }

    // YENİ: Karşı tarafın görüntü boyutu değişti → dikey mi yatay mı?
    // Sadece yön DEĞİŞTİYSE ekranı yenile (her boyut olayında gereksiz yenileme olmasın)
    private void OnRemoteVideoResized(int width, int height)
    {
        var isPortrait = height > width;
        if (isPortrait == IsRemotePortrait) return;

        IsRemotePortrait = isPortrait;
        Notify();
    }

    private async Task OnCallRejectedAsync(Guid fromUserId)
    {
        if (fromUserId != PeerUserId) return;
        await ResetAsync($"{PeerName} aramayı reddetti.");
    }

    private async Task OnCallEndedAsync(Guid fromUserId)
    {
        if (fromUserId != PeerUserId) return;

        // Bende çalıyorken arayan vazgeçtiyse mesaj gösterme:
        // sunucu "cevapsız arama" mesajını kaydetti, bildirim + ses o yoldan geliyor.
        var message = State == CallState.Incoming ? null : "Görüşme sona erdi.";

        await ResetAsync(message);
    }

    public async Task HangUpAsync(string? message = null)
    {
        if (State == CallState.Idle)
            return;

        await InvokeSafeAsync(EndCallMethod);
        await ResetAsync(message ?? (State == CallState.Outgoing ? null : "Görüşme sona erdi."));
    }

    public async Task ToggleAudioAsync()
    {
        IsAudioEnabled = !IsAudioEnabled;
        await _webRtc.SetAudioEnabledAsync(IsAudioEnabled);
        Notify();
    }

    public async Task ToggleVideoAsync()
    {
        IsVideoEnabled = !IsVideoEnabled;
        await _webRtc.SetVideoEnabledAsync(IsVideoEnabled);
        Notify();
    }

    public Task AttachVideosAsync(ElementReference localVideo, ElementReference remoteVideo) =>
        _webRtc.AttachVideosAsync(localVideo, remoteVideo);

    // =====================================================================
    // YARDIMCILAR
    // =====================================================================

    private void SetPeer(Guid userId, string name, string? profileUrl)
    {
        PeerUserId = userId;
        PeerName = name;
        PeerProfileUrl = profileUrl;
    }

    private async Task ResetAsync(string? statusMessage)
    {
        CancelRingTimeout();
        await StopToneAsync();
        await _webRtc.HangUpAsync();

        State = CallState.Idle;
        PeerUserId = null;
        PeerName = string.Empty;
        PeerProfileUrl = null;
        IsAudioEnabled = true;
        IsVideoEnabled = true;
        IsRemotePortrait = false;   // YENİ
        CallStartedAt = null;
        StatusMessage = statusMessage;
        Notify();

        if (statusMessage is not null)
            _ = ClearStatusLaterAsync(statusMessage);
    }

    private async Task ClearStatusLaterAsync(string message)
    {
        await Task.Delay(4000);
        if (StatusMessage == message)
        {
            StatusMessage = null;
            Notify();
        }
    }

    private void StartRingTimeout()
    {
        CancelRingTimeout();
        _ringTimeout = new CancellationTokenSource();
        _ = RingTimeoutAsync(_ringTimeout.Token);
    }

    private async Task RingTimeoutAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(RingTimeoutSeconds), token);
            if (State == CallState.Outgoing)
                await HangUpAsync($"{PeerName} cevap vermedi.");
        }
        catch (TaskCanceledException)
        {
        }
    }

    private void CancelRingTimeout()
    {
        _ringTimeout?.Cancel();
        _ringTimeout = null;
    }

    private async Task InvokeSafeAsync(string method, params object?[] args)
    {
        if (_connection?.State != HubConnectionState.Connected)
            return;

        try
        {
            await _connection.InvokeCoreAsync(method, args);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hub çağrısı başarısız ({method}): {ex.Message}");
        }
    }

    private async Task StartToneAsync(string kind)
    {
        try { await _js.InvokeVoidAsync("startRingtone", kind); } catch { }
    }

    private async Task StopToneAsync()
    {
        try { await _js.InvokeVoidAsync("stopRingtone"); } catch { }
    }

    private void Notify() => Changed?.Invoke();
}