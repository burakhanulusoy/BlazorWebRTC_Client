using BlazorWebRTC_Application.Base;
using BlazorWebRTC_Application.Features.Commands.UserCommands;
using BlazorWebRTC_Application.Features.Results.UserResults;
using BlazorWebRTC_Application.Services.Jwt;
using BlazorWebRTC_Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace BlazorWebRTC_Application.Features.Handlers.UserHandlers
{
    public class LoginUserCommandHandler(UserManager<AppUser> _userManager,
                                        IJwtService _jwtService) : IRequestHandler<LoginUserCommand, BaseResult<LoginCommandResult>>
    {

        private const string InvalidCredentialsMessage = "E-Posta veya þifreniz hatalý.Lütfen kontrol ediniz.";

        public async Task<BaseResult<LoginCommandResult>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {

            var user = await _userManager.FindByEmailAsync(request.Email!);

            if (user is null)
            {
                return BaseResult<LoginCommandResult>.Fail(InvalidCredentialsMessage);
            }

            if (await _userManager.IsLockedOutAsync(user))
                return BaseResult<LoginCommandResult>.Fail("Çok fazla hatalý deneme yaptýnýz. Lütfen birkaç dakika sonra tekrar deneyin.");


            if (!await _userManager.CheckPasswordAsync(user, request.Password))
            {
                await _userManager.AccessFailedAsync(user);
                return BaseResult<LoginCommandResult>.Fail(InvalidCredentialsMessage);
            }

            var token = await _jwtService.GenerateTokenAsync(user);

            return BaseResult<LoginCommandResult>.Success(token);



        }
    }
}
