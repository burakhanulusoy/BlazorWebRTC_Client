using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Results.MessageResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Queries.MessageQueries;

// Before: null → en son mesajlar, dolu → o zamandan daha eskiler
public record GetMessagesQuery(Guid FriendUserId, DateTime? Before) : IRequest<BaseResult<List<MessageResult>>>;