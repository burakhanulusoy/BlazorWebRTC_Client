using BlazorWebRTC_Domain.Entities.Common;

namespace BlazorWebRTC_Domain.Entities
{
    public class MessageRoom : BaseEntity
    {

        public Guid? SenderUserId { get; set; }
        public AppUser? SenderUser { get; set; }

        public Guid? ReceiverUserId { get; set; }
        public AppUser? ReceiverUser { get; set; }


        public IList<Message> Messages { get; set; } = new List<Message>();

    }
}
