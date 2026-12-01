using BlazorWebRTC_Application.Features.Commands.FriendCommands;
using BlazorWebRTC_Application.Features.Queries.FriendQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlazorWebRTC_API.Controllers
{
    [Authorize]
    [Route("api/friends")]
    [ApiController]
    public class FriendsController(IMediator _mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetFriends(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetFriendsQuery(), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{friendUserId:guid}/remove")]
        public async Task<IActionResult> RemoveFriend(Guid friendUserId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new RemoveFriendCommand(friendUserId), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }
    }
}