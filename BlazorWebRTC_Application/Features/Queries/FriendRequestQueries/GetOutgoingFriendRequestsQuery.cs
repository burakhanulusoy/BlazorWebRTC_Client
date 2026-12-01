using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Results.FriendRequestResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Queries.FriendRequestQueries;

public record GetOutgoingFriendRequestsQuery : IRequest<BaseResult<List<GetOutgoingFriendRequestsQueryResult>>>;