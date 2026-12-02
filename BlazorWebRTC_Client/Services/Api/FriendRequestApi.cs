using BlazorWebRTC_Client.Models;
using System.Net.Http.Json;

namespace BlazorWebRTC_Client.Services.Api;

public class FriendRequestApi(HttpClient _http)
{
    // POST api/friend-requests/send   body: { "receiverUserId": "..." }
    public async Task<BaseResult<Guid?>> SendAsync(Guid receiverUserId)
    {
        var response = await _http.PostAsJsonAsync("api/friend-requests/send", new { receiverUserId });
        return await response.ReadBaseResultAsync<Guid?>();
    }

    // POST api/friend-requests/{id}/accept   (body yok, Id adreste)
    public async Task<BaseResult<bool?>> AcceptAsync(Guid requestId)
    {
        var response = await _http.PostAsync($"api/friend-requests/{requestId}/accept", null);
        return await response.ReadBaseResultAsync<bool?>();
    }

    // POST api/friend-requests/{id}/reject
    public async Task<BaseResult<bool?>> RejectAsync(Guid requestId)
    {
        var response = await _http.PostAsync($"api/friend-requests/{requestId}/reject", null);
        return await response.ReadBaseResultAsync<bool?>();
    }

    // DELETE api/friend-requests/{id}/cancel
    public async Task<BaseResult<bool?>> CancelAsync(Guid requestId)
    {
        var response = await _http.DeleteAsync($"api/friend-requests/{requestId}/cancel");
        return await response.ReadBaseResultAsync<bool?>();
    }

    // GET api/friend-requests/incoming → bana gelen bekleyen istekler
    public async Task<BaseResult<List<IncomingRequestItem>>> GetIncomingAsync()
    {
        var response = await _http.GetAsync("api/friend-requests/incoming");
        return await response.ReadBaseResultAsync<List<IncomingRequestItem>>();
    }

    // GET api/friend-requests/outgoing → benim gönderdiğim bekleyen istekler
    public async Task<BaseResult<List<OutgoingRequestItem>>> GetOutgoingAsync()
    {
        var response = await _http.GetAsync("api/friend-requests/outgoing");
        return await response.ReadBaseResultAsync<List<OutgoingRequestItem>>();
    }

}