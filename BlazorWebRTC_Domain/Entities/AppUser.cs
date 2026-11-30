using Microsoft.AspNetCore.Identity;

namespace BlazorWebRTC_Domain.Entities
{
    public class AppUser : IdentityUser<Guid>
    {

        public string FullName { get; set; }
        public string? ProfileUrl { get; set; }

        public IList<UserFriend> Friends { get; set; } = new List<UserFriend>();



    }
}
