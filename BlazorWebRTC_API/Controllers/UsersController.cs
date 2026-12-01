using BlazorWebRTC_Application.Features.Commands.UserCommands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BlazorWebRTC_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(IMediator _mediator) : ControllerBase
    {

        [HttpPost("register")]
        public async Task<IActionResult> RegisterUser([FromForm] RegisterUserCommand command)
        {
            var result = await _mediator.Send(command);

            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserCommand command)
        {
            var result = await _mediator.Send(command);

            return result.IsSuccessful ? Ok(result) : Unauthorized(result);

        }








    }
}
