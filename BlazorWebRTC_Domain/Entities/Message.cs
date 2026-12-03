using BlazorWebRTC_Domain.Entities.Common;

namespace BlazorWebRTC_Domain.Entities
{
    public class Message : BaseEntity
    {

        public string MessageContent { get; set; }
        public Guid MessageRoomId { get; set; }
        public MessageRoom MessageRoom { get; set; }
        public Guid AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        // Alýcýnýn mesajý okuduðu zaman (UTC). null = henüz okunmadý
        public DateTime? ReadAt { get; set; }


    }
}
