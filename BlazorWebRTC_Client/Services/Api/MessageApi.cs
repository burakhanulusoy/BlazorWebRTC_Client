using BlazorWebRTC_Client.Models;
using System.Net.Http.Json;

namespace BlazorWebRTC_Client.Services.Api;

public class MessageApi(HttpClient _http)
{
    // GET api/messages/{friendUserId}              → son 30 mesaj
    // GET api/messages/{friendUserId}?before=...   → daha eskiler
    public async Task<BaseResult<List<MessageItem>>> GetMessagesAsync(Guid friendUserId, DateTime? before = null)
    {
        var url = $"api/messages/{friendUserId}";

        if (before is not null)
        {
            var iso = before.Value.ToUniversalTime().ToString("o");
            url += $"?before={Uri.EscapeDataString(iso)}";
        }

        var response = await _http.GetAsync(url);
        return await response.ReadBaseResultAsync<List<MessageItem>>();
    }

    // POST api/messages/{friendUserId}/send   body: { "content": "..." }
    public async Task<BaseResult<MessageItem>> SendAsync(Guid friendUserId, string content)
    {
        var response = await _http.PostAsJsonAsync($"api/messages/{friendUserId}/send", new { content });
        return await response.ReadBaseResultAsync<MessageItem>();
    }

    // POST api/messages/{friendUserId}/read → "bu arkadaştan gelen mesajları okudum"
    public async Task<BaseResult<bool?>> MarkAsReadAsync(Guid friendUserId)
    {
        var response = await _http.PostAsync($"api/messages/{friendUserId}/read", null);
        return await response.ReadBaseResultAsync<bool?>();
    }

    // YENİ: GET api/messages/conversations → sohbetlerim (son mesaj + okunmamış sayısı)
    public async Task<BaseResult<List<ConversationItem>>> GetConversationsAsync()
    {
        var response = await _http.GetAsync("api/messages/conversations");
        return await response.ReadBaseResultAsync<List<ConversationItem>>();
    }
}