using BlazorWebRTC_Application.Base;
using MediatR;

namespace BlazorWebRTC_Application.Features.Commands.FriendRequestCommands;

public record RejectFriendRequestCommand(Guid RequestId) : IRequest<BaseResult<bool>>;