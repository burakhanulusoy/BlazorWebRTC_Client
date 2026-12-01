using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Results.UserResults;
using MediatR;

namespace BlazorWebRTC_Application.Features.Commands.UserCommands;

public record LoginUserCommand(string? Email, string? Password) : IRequest<BaseResult<LoginCommandResult>>;
