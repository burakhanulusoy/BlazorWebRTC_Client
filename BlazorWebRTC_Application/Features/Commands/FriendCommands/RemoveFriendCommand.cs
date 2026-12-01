using BlazorWebRTC_Application.Base;
using MediatR;

namespace BlazorWebRTC_Application.Features.Commands.FriendCommands;

public record RemoveFriendCommand(Guid FriendUserId) : IRequest<BaseResult<bool>>;