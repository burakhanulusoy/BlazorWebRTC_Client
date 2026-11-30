using AutoMapper;
using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Commands.UserCommands;
using BlazorWebRTC_Application.Services.FileServices;
using BlazorWebRTC_Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BlazorWebRTC_Application.Features.Handlers.UserHandlers
{
    public class RegisterUserCommandHandler(
        UserManager<AppUser> userManager,
        IMapper mapper,
        IFileService fileService)
        : IRequestHandler<RegisterUserCommand, BaseResult<Guid>>
    {
        public async Task<BaseResult<Guid>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var user = mapper.Map<AppUser>(request);

            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                return BaseResult<Guid>.Fail(result.Errors);

            if (request.ProfilePicture is not null && request.ProfilePicture.Length > 0)
            {
                user.ProfileUrl = await fileService.SaveAsync(request.ProfilePicture, "profiles", cancellationToken);
                await userManager.UpdateAsync(user);
            }

            return BaseResult<Guid>.Success(user.Id);
        }
    }
}