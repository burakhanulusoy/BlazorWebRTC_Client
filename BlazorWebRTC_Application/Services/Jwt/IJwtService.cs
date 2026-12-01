using BlazorWebRTC_Application.Features.Results.UserResults;
using BlazorWebRTC_Domain.Entities;

namespace BlazorWebRTC_Application.Services.Jwt
{
    public interface IJwtService
    {

        Task<LoginCommandResult> GenerateTokenAsync(AppUser user);




    }
}
