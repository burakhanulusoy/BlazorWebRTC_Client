using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Results.UserResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Queries.UserQueries;

public record GetUsersQuery : IRequest<BaseResult<List<UserListItemResult>>>;