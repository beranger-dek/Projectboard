using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projectboard.Application.Features.Board.Commands.CreateBoardInvite;
using Projectboard.Application.Features.Board.Commands.RespondToInvite;
using Projectboard.Application.Features.Board.Queries.GetPendingInvitesForUser;
using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Api.Controllers
{
    [ApiController]
    [Route("api")]
    [Authorize]
    public class InvitesController : ControllerBase
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;

        public InvitesController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub")!.Value);

        public record CreateInviteRequest(string Email);
        public record RespondRequest(bool Accept);

        [HttpPost("boards/{boardId:guid}/invites")]
        public IActionResult CreateInvite(Guid boardId, CreateInviteRequest request)
        {
            var result = _commandDispatcher.Dispatch(new CreateBoardInviteCommand(boardId, CurrentUserId, request.Email));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpGet("invites")]
        public IActionResult GetMine()
        {
            var result = _queryDispatcher.Dispatch(new GetPendingInvitesForUserQuery(CurrentUserId));
            return Ok(result.Data);
        }

        [HttpPost("invites/{inviteId:guid}/respond")]
        public IActionResult Respond(Guid inviteId, RespondRequest request)
        {
            var result = _commandDispatcher.Dispatch(new RespondToInviteCommand(inviteId, CurrentUserId, request.Accept));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }
    }
}