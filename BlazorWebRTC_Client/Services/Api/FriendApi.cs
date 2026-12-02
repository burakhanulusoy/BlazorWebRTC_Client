using BlazorWebRTC_Client.Models;

namespace BlazorWebRTC_Client.Services.Api;

public class FriendApi(HttpClient _http)
{
    // GET api/friends → arkadaş listem
    public async Task<BaseResult<List<FriendItem>>> GetFriendsAsync()
    {
        var response = await _http.GetAsync("api/friends");
        return await response.ReadBaseResultAsync<List<FriendItem>>();
    }

    // DELETE api/friends/{friendUserId}/remove → arkadaşlıktan çıkar
    // (bool? → değer tipi kuralı: hata durumunda "data": null gelebilir)
    public async Task<BaseResult<bool?>> RemoveAsync(Guid friendUserId)
    {
        var response = await _http.DeleteAsync($"api/friends/{friendUserId}/remove");
        return await response.ReadBaseResultAsync<bool?>();
    }
}