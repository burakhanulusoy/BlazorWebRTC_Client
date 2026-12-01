using BlazorWebRTC_Application.Features.Results.UserResults;
using BlazorWebRTC_Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlazorWebRTC_Application.Services.Jwt
{
    public class JwtService(UserManager<AppUser> _userManager,
                            IOptions<JwtTokenOptions> _options) : IJwtService
    {
        public async Task<LoginCommandResult> GenerateTokenAsync(AppUser user)
        {

            var now = DateTime.UtcNow;

            var expiresAt = now.AddMinutes(_options.Value.ExpireInMinutes);

            var claims = new List<Claim>
            {

                new(JwtRegisteredClaimNames.Sub,user.Id.ToString()),
                new(JwtRegisteredClaimNames.UniqueName,user.UserName),
                new(JwtRegisteredClaimNames.Email,user.Email),
                new(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
                new("FullName",user.FullName),
                new("ProfileUrl",user.ProfileUrl ?? string.Empty)
            };


            var roles = await _userManager.GetRolesAsync(user);

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Value.Key));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _options.Value.Issuer,
                audience: _options.Value.Audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: credentials
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginCommandResult(tokenString, expiresAt);


        }
    }
}
