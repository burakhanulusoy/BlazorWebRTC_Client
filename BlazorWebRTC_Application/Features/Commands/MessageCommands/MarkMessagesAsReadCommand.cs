using BlazorWebRTC_Application.Base;
using MediatR;

namespace BlazorWebRTC_Application.Features.Commands.MessageCommands;

// "Bu arkadaþýmdan gelen mesajlarý okudum"
public record MarkMessagesAsReadCommand(Guid FriendUserId) : IRequest<BaseResult<bool>>;