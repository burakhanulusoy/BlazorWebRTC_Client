using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Results.MessageResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Queries.MessageQueries;

public record GetConversationsQuery : IRequest<BaseResult<List<GetConversationsQueryResult>>>;