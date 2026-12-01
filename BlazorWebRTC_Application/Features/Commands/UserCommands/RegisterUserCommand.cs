using BlazorWebRTC_Application.Base;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace BlazorWebRTC_Application.Features.Commands.UserCommands;

public record RegisterUserCommand(
    string? Username,
    string? Email,
    string? Password,
    string? ConfirmPassword,
    string? PhoneNumber,
    string? FullName,
    IFormFile? ProfilePicture
) : IRequest<BaseResult<Guid>>;
