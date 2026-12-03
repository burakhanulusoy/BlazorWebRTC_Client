using BlazorWebRTC_Application.Features.Results.FriendRequestResults;
using BlazorWebRTC_Application.Features.Results.FriendResults;
using BlazorWebRTC_Domain.Entities;

namespace BlazorWebRTC_Application.Contracts
{
    public interface IFriendshipRepository
    {
        // Bu method, iki kullanıcı arasında arkadaşlık olup olmadığını kontrol eder ve boolean bir değer döndürür.
        Task<bool> AreFriendsAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken);

        // Bu method, iki kullanıcı arasında bekleyen bir arkadaşlık isteği olup olmadığını kontrol eder ve boolean bir değer döndürür.
        Task<bool> HasPendingRequestBetweenAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken);

        // Bu method, kullanıcıya gelen arkadaşlık isteklerini alır ve GetIncomingFriendRequestsQueryResult tipinde bir liste döndürür.
        Task AddRequestAsync(Request request, CancellationToken cancellationToken);




        // bu method, kullanıcıya gelen arkadaşlık isteklerini alır ve GetIncomingFriendRequestsQueryResult tipinde bir liste döndürür.
        Task<List<GetIncomingFriendRequestsQueryResult>> GetIncomingPendingRequestsAsync(Guid receiverUserId, CancellationToken cancellationToken);




        Task<Request?> GetRequestByIdAsync(Guid requestId, CancellationToken cancellationToken);
        Task AcceptRequestAsync(Request request, CancellationToken cancellationToken);
        Task RejectRequestAsync(Request request, CancellationToken cancellationToken);



        Task<List<GetOutgoingFriendRequestsQueryResult>> GetOutgoingPendingRequestsAsync(Guid senderUserId, CancellationToken cancellationToken);
        Task CancelRequestAsync(Request request, CancellationToken cancellationToken);






        Task<List<GetFriendsQueryResult>> GetFriendsAsync(Guid userId, CancellationToken cancellationToken);
        Task<UserFriend?> GetFriendshipAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken);
        Task RemoveFriendshipAsync(UserFriend friendship, CancellationToken cancellationToken);



        Task<List<Guid>> GetFriendIdsAsync(Guid userId, CancellationToken cancellationToken);


    }
}