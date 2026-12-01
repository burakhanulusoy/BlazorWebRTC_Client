namespace BlazorWebRTC_Application.Contracts
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }
    }
}