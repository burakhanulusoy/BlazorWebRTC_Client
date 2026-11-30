using BlazorWebRTC_Domain.Entities.Common;

namespace BlazorWebRTC_Domain.Entities
{
    public class UserFriend : BaseEntity
    {
        public IList<AppUser> Users { get; set; } = new List<AppUser>();
    }
}