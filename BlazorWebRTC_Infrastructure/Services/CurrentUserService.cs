using BlazorWebRTC_Application.Contracts;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace BlazorWebRTC_Infrastructure.Services
{
    // Giriþ yapmýþ kullanýcýnýn bilgilerini, gelen isteðin JWT token'ýndan okur.
    public class CurrentUserService(IHttpContextAccessor _httpContextAccessor) : ICurrentUserService
    {
        public Guid? UserId
        {
            get
            {
                // O anki HTTP isteðindeki kullanýcý. Token geçerliyse içi claim'lerle dolu gelir.
                var user = _httpContextAccessor.HttpContext?.User;

                // JwtService'te Id'yi "sub" claim'ine yazmýþtýk.
                // .NET token'ý okurken "sub" adýný ClaimTypes.NameIdentifier'a çevirir, önce ona bakýyoruz.
                // Çeviri kapalýysa diye "sub"a da bakýyoruz.
                var id = user?.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? user?.FindFirstValue(JwtRegisteredClaimNames.Sub);

                // Id geçerli bir Guid ise döndür. Token yoksa ya da bozuksa null döner.
                return Guid.TryParse(id, out var userId) ? userId : null;
            }
        }
    }
}