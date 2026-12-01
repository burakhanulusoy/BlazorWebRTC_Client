using BlazorWebRTC_Application.Base;
using MediatR;

namespace BlazorWebRTC_Application.Features.Commands.FriendRequestCommands;

public record SendFriendRequestCommand(Guid? ReceiverUserId) : IRequest<BaseResult<Guid>>;