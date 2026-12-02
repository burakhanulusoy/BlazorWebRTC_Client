using BlazorWebRTC_Client.Models;

namespace BlazorWebRTC_Client.Services.Api;

// GÖREVİ: Kullanıcılarla ilgili API çağrıları.
public class UserApi(HttpClient _http)
{
    // GET api/users/others → giriş yapan dışındaki kullanıcılar
    // Token'ı burada eklemiyoruz, AuthTokenHandler otomatik ekliyor.
    public async Task<BaseResult<List<UserItem>>> GetOthersAsync()
    {
        var response = await _http.GetAsync("api/users/others");
        return await response.ReadBaseResultAsync<List<UserItem>>();
    }
}