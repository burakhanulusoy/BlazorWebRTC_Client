using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazorWebRTC_Client.Services;

// GÖREVİ: webrtc.js ile C# arasında köprü.
//   C# → JS : _module.InvokeAsync(...)
//   JS → C# : [JSInvokable] metotlar
public class WebRtcInterop(IJSRuntime _js) : IAsyncDisposable
{
    private IJSObjectReference? _module;
    private DotNetObjectReference<WebRtcInterop>? _selfRef;

    // ---------- JS'ten gelen olaylar ----------
    public event Func<string, Task>? IceCandidateFound;
    public event Action? RemoteStreamStarted;
    public event Action<string>? ConnectionStateChanged;

    // YENİ: Karşı tarafın görüntü boyutu belli oldu ya da değişti (genişlik, yükseklik)
    public event Action<int, int>? RemoteVideoResized;

    private async Task<IJSObjectReference> GetModuleAsync() =>
        _module ??= await _js.InvokeAsync<IJSObjectReference>("import", "./js/webrtc.js");

    // ---------- C# → JS ----------

    public async Task<string?> StartLocalMediaAsync() =>
        await (await GetModuleAsync()).InvokeAsync<string?>("startLocalMedia");

    public async Task AttachVideosAsync(ElementReference localVideo, ElementReference remoteVideo) =>
        await (await GetModuleAsync()).InvokeVoidAsync("attachVideos", localVideo, remoteVideo);

    public async Task CreatePeerConnectionAsync()
    {
        _selfRef ??= DotNetObjectReference.Create(this);
        await (await GetModuleAsync()).InvokeVoidAsync("createPeerConnection", _selfRef);
    }

    public async Task<string> CreateOfferAsync() =>
        await (await GetModuleAsync()).InvokeAsync<string>("createOffer");

    public async Task<string> HandleOfferAsync(string offerJson) =>
        await (await GetModuleAsync()).InvokeAsync<string>("handleOffer", offerJson);

    public async Task HandleAnswerAsync(string answerJson) =>
        await (await GetModuleAsync()).InvokeVoidAsync("handleAnswer", answerJson);

    public async Task AddIceCandidateAsync(string candidateJson) =>
        await (await GetModuleAsync()).InvokeVoidAsync("addIceCandidate", candidateJson);

    public async Task SetAudioEnabledAsync(bool enabled) =>
        await (await GetModuleAsync()).InvokeVoidAsync("setAudioEnabled", enabled);

    public async Task SetVideoEnabledAsync(bool enabled) =>
        await (await GetModuleAsync()).InvokeVoidAsync("setVideoEnabled", enabled);

    public async Task HangUpAsync()
    {
        if (_module is not null)
            await _module.InvokeVoidAsync("hangUp");
    }

    // ---------- JS → C# ----------

    [JSInvokable]
    public async Task OnIceCandidate(string candidateJson)
    {
        if (IceCandidateFound is not null)
            await IceCandidateFound.Invoke(candidateJson);
    }

    [JSInvokable]
    public void OnRemoteStreamStarted() => RemoteStreamStarted?.Invoke();

    [JSInvokable]
    public void OnConnectionStateChanged(string state) => ConnectionStateChanged?.Invoke(state);

    // YENİ: webrtc.js'teki reportRemoteSize() bunu çağırıyor
    [JSInvokable]
    public void OnRemoteVideoResized(int width, int height) => RemoteVideoResized?.Invoke(width, height);

    public async ValueTask DisposeAsync()
    {
        await HangUpAsync();
        _selfRef?.Dispose();

        if (_module is not null)
            await _module.DisposeAsync();
    }
}