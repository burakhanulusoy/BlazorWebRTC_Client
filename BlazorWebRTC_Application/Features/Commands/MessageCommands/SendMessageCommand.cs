using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Results.MessageResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Commands.MessageCommands;

// ReceiverUserId adresten, Content body'den gelecek (controller birleþtiriyor)
public record SendMessageCommand(Guid ReceiverUserId, string? Content) : IRequest<BaseResult<MessageResult>>;