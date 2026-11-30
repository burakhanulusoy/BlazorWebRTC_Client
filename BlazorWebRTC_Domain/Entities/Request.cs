using BlazorWebRTC_Domain.Entities.Common;

namespace BlazorWebRTC_Domain.Entities
{
    public enum RequestStatus { Pending = 0, Accepted = 1, Denied = 2 }

    public class Request : BaseEntity
    {
        public RequestStatus Status { get; set; } = RequestStatus.Pending;

        public Guid SenderUserId { get; set; }
        public AppUser SenderUser { get; set; } = null!;

        public Guid ReceiverUserId { get; set; }
        public AppUser ReceiverUser { get; set; } = null!;
    }
}