using BlazorWebRTC_Application.Features.Commands.MessageCommands;
using BlazorWebRTC_Application.Features.Queries.MessageQueries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlazorWebRTC_API.Controllers
{
    [Authorize]
    [Route("api/messages")]
    [ApiController]
    public class MessagesController(IMediator _mediator) : ControllerBase
    {
        // GET api/messages/{friendUserId}              → son 30 mesaj
        // GET api/messages/{friendUserId}?before=...   → o zamandan önceki 30 mesaj
        [HttpGet("{friendUserId:guid}")]
        public async Task<IActionResult> GetMessages(Guid friendUserId, [FromQuery] DateTime? before, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetMessagesQuery(friendUserId, before), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        // POST api/messages/{friendUserId}/send   body: { "content": "Merhaba!" }
        [HttpPost("{friendUserId:guid}/send")]
        public async Task<IActionResult> SendMessage(Guid friendUserId, SendMessageRequest request, CancellationToken cancellationToken)
        {
            // Alıcı adresten, içerik body'den → tek command'da birleştir
            var result = await _mediator.Send(new SendMessageCommand(friendUserId, request.Content), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }


        // GET api/messages/conversations → sohbet listem
        // ({friendUserId:guid} endpoint'iyle karışmaz, çünkü "conversations" bir Guid değil)
        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetConversationsQuery(), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

        // POST api/messages/{friendUserId}/read → bu arkadaştan gelen mesajları okudum
        [HttpPost("{friendUserId:guid}/read")]
        public async Task<IActionResult> MarkAsRead(Guid friendUserId, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new MarkMessagesAsReadCommand(friendUserId), cancellationToken);
            return result.IsSuccessful ? Ok(result) : BadRequest(result);
        }

    }

    // Body'de sadece mesaj içeriği geliyor (alıcı adreste, gönderen token'da)
    public record SendMessageRequest(string? Content);
}