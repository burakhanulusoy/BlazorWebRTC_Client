using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Results.FriendResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Queries.FriendQueries;

public record GetFriendsQuery : IRequest<BaseResult<List<GetFriendsQueryResult>>>;