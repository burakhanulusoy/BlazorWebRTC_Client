using BlazorWebRTC_Application.Features.Commands.FriendRequestCommands;
using BlazorWebRTC_Application.Features.Queries.FriendRequestQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlazorWebRTC_API.Controllers
{
    [Authorize]
    [Route("api/friend-requests")]
    [ApiController]
    public class FriendRequestsController(IMediator _mediator) : ControllerBase
    {
        [HttpPost("send")]
        public async Task<IActionResult> SendFriendRequest(SendFriendRequestCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }


        [HttpGet("incoming")]
        public async Task<IActionResult> GetIncomingFriendRequests(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetIncomingFriendRequestsQuery(), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        //:guid ifadesi, adresteki değerin geçerli bir Guid olmasını şart koşuyor. Bozuk bir Id gönderilirse istek controller'a hiç ulaşmaz ve 404 döner.

        [HttpPost("{requestId:guid}/accept")]
        public async Task<IActionResult> AcceptFriendRequest(Guid requestId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new AcceptFriendRequestCommand(requestId), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpPost("{requestId:guid}/reject")]
        public async Task<IActionResult> RejectFriendRequest(Guid requestId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new RejectFriendRequestCommand(requestId), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpGet("outgoing")]
        public async Task<IActionResult> GetOutgoingFriendRequests(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetOutgoingFriendRequestsQuery(), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("{requestId:guid}/cancel")]
        public async Task<IActionResult> CancelFriendRequest(Guid requestId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CancelFriendRequestCommand(requestId), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }




    }
}