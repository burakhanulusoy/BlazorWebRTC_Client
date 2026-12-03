using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Contracts;
using BlazorWebRTC_Application.Features.Queries.MessageQueries;
using BlazorWebRTC_Application.Features.Results.MessageResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Handlers.MessageHandlers
{
    public class GetConversationsQueryHandler(IMessageRepository _messageRepository,
                                              ICurrentUserService _currentUserService)
        : IRequestHandler<GetConversationsQuery, BaseResult<List<GetConversationsQueryResult>>>
    {
        public async Task<BaseResult<List<GetConversationsQueryResult>>> Handle(GetConversationsQuery request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;
            if (currentUserId is null)
                return BaseResult<List<GetConversationsQueryResult>>.Fail("Oturum bulunamadý. Lütfen tekrar giriþ yapýn.");

            var conversations = await _messageRepository.GetConversationsAsync(currentUserId.Value, cancellationToken);

            return BaseResult<List<GetConversationsQueryResult>>.Success(conversations);
        }
    }
}