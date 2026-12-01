namespace BlazorWebRTC_Application.Features.Results.FriendResults;

public record GetFriendsQueryResult(
    Guid FriendUserId,          // arkadaþlýktan çýkarma ve mesajlaþmada bu Id kullanýlacak
    string UserName,
    string FullName,
    string? ProfileUrl,
    DateTime FriendsSince);     // ne zamandan beri arkadaþýz