using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Projectboard.Api.Controllers;
using Projectboard.Application.Features.Board.Commands.AddCard;
using Projectboard.Application.Features.Board.Commands.AddColumn;
using Projectboard.Application.Features.Board.Commands.AssignUserToCard;
using Projectboard.Application.Features.Board.Commands.CreateBoard;
using Projectboard.Application.Features.Board.Commands.DeleteBoard;
using Projectboard.Application.Features.Board.Commands.DeleteCard;
using Projectboard.Application.Features.Board.Commands.DeleteColumn;
using Projectboard.Application.Features.Board.Commands.MoveCard;
using Projectboard.Application.Features.Board.Commands.RenameBoard;
using Projectboard.Application.Features.Board.Commands.RenameColumn;
using Projectboard.Application.Features.Board.Commands.UnassignUserFromCard;
using Projectboard.Application.Features.Board.Commands.UpdateCard;
using Projectboard.Application.Features.Board.Queries.GetBoardById;
using Projectboard.Application.Features.Board.Queries.GetBoardForUser;
using Projectboard.Application.Features.Board.Queries.GetBoardMembers;
using Projectboard.Application.Features.Board.Commands.AddComment;
using Projectboard.Application.Features.Board.Commands.DeleteComment;
using Projectboard.Application.Features.Board.Commands.SeedDemoBoard;
using Projectboard.Domain.Entities;
using Projectboard.Infrastructure.Cqs;
using Projectboard.Tools.CommandQuerySeparation;
using System.Security.Claims;

namespace Projectboard.Api.Controllers
{
    [ApiController]
    [Route("api/boards")]
    [Authorize]
    public class BoardsController : ControllerBase
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;
        private readonly IHostEnvironment _env;

        public BoardsController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher, IHostEnvironment env)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
            _env = env;
        }

        public record CreateBoardRequest(string Name);
        public record RenameBoardRequest(string Name);
        public record AddColumnRequest(string Title);
        public record RenameColumnRequest(string Title);
        public record AddCardRequest(string Title);
        public record MoveCardRequest(Guid SourceColumnId, Guid TargetColumnId, int TargetIndex);
        public record UpdateCardRequest(string? Title, string? Description, bool DueDateProvided, DateTime? DueDate, string? Priority, string? ColorId);
        public record AssignUserRequest(Guid UserId);
        public record AddCommentRequest(string Text);


        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub")!.Value);
        private string CurrentUserName =>
            User.FindFirst("name")?.Value ?? "Unknown";

        [HttpPost]
        public IActionResult Create(CreateBoardRequest request)
        {
            var command = new CreateBoardCommand(request.Name, CurrentUserId);
            var result = _commandDispatcher.Dispatch(command);

            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return Ok(new { id = result.Data });
        }

        [HttpPut("{id:guid}")]
        public IActionResult Rename(Guid id, RenameBoardRequest request)
        {
            var command = new RenameBoardCommand(id, CurrentUserId, request.Name);
            var result = _commandDispatcher.Dispatch(command);

            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public IActionResult Delete(Guid id)
        {
            var command = new DeleteBoardCommand(id, CurrentUserId);
            var result = _commandDispatcher.Dispatch(command);

            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var query = new GetBoardsForUserQuery(CurrentUserId);
            var result = _queryDispatcher.Dispatch(query);
            return Ok(result.Data);
        }

        [HttpGet("{id:guid}")]
        public IActionResult GetById(Guid id)
        {
            var query = new GetBoardByIdQuery(id, CurrentUserId);
            var result = _queryDispatcher.Dispatch(query);

            if (result.IsFailure)
            {
                return result.Error.Code == "Board.NotFound" ? NotFound() : Forbid();
            }

            return Ok(result.Data);
        }

        [HttpGet("{boardId:guid}/members")]
        public IActionResult GetMembers(Guid boardId)
        {
            var result = _queryDispatcher.Dispatch(new GetBoardMembersQuery(boardId, CurrentUserId));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return Ok(result.Data);
        }

        [HttpPost("{boardId:guid}/columns")]
        public IActionResult AddColumn(Guid boardId, AddColumnRequest request)
        {
            var result = _commandDispatcher.Dispatch(new AddColumnCommand(boardId, CurrentUserId, CurrentUserName, request.Title));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return Ok(new { id = result.Data });
        }

        [HttpPut("{boardId:guid}/columns/{columnId:guid}")]
        public IActionResult RenameColumn(Guid boardId, Guid columnId, RenameColumnRequest request)
        {
            var result = _commandDispatcher.Dispatch(new RenameColumnCommand(boardId, CurrentUserId, columnId, request.Title));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpDelete("{boardId:guid}/columns/{columnId:guid}")]
        public IActionResult DeleteColumn(Guid boardId, Guid columnId)
        {
            var result = _commandDispatcher.Dispatch(new DeleteColumnCommand(boardId, CurrentUserId, columnId));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpPost("{boardId:guid}/columns/{columnId:guid}/cards")]
        public IActionResult AddCard(Guid boardId, Guid columnId, AddCardRequest request)
        {
            var result = _commandDispatcher.Dispatch(new AddCardCommand(boardId, CurrentUserId, columnId, request.Title, CurrentUserName));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return Ok(new { id = result.Data });
        }

        [HttpDelete("{boardId:guid}/columns/{columnId:guid}/cards/{cardId:guid}")]
        public IActionResult DeleteCard(Guid boardId, Guid columnId, Guid cardId)
        {
            var result = _commandDispatcher.Dispatch(new DeleteCardCommand(boardId, CurrentUserId, columnId, cardId, CurrentUserName));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpPost("{boardId:guid}/cards/{cardId:guid}/move")]
        public IActionResult MoveCard(Guid boardId, Guid cardId, MoveCardRequest request)
        {
            var command = new MoveCardCommand(boardId, CurrentUserId, cardId, request.SourceColumnId, request.TargetColumnId, request.TargetIndex, CurrentUserName);
            var result = _commandDispatcher.Dispatch(command);
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpPatch("{boardId:guid}/columns/{columnId:guid}/cards/{cardId:guid}")]
        public IActionResult UpdateCard(Guid boardId, Guid columnId, Guid cardId, UpdateCardRequest request)
        {
            Priority? priority = request.Priority is not null
                ? Enum.Parse<Priority>(request.Priority, ignoreCase: true)
                : null;

            var command = new UpdateCardCommand(
                boardId, CurrentUserId, columnId, cardId,
                request.Title, request.Description,
                request.DueDateProvided, request.DueDate,
                priority, request.ColorId);

            var result = _commandDispatcher.Dispatch(command);
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpPost("{boardId:guid}/columns/{columnId:guid}/cards/{cardId:guid}/assignees")]
        public IActionResult AssignUser(Guid boardId, Guid columnId, Guid cardId, AssignUserRequest request)
        {
            var result = _commandDispatcher.Dispatch(new AssignUserToCardCommand(boardId, CurrentUserId, columnId, cardId, request.UserId));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpDelete("{boardId:guid}/columns/{columnId:guid}/cards/{cardId:guid}/assignees/{userId:guid}")]
        public IActionResult UnassignUser(Guid boardId, Guid columnId, Guid cardId, Guid userId)
        {
            var result = _commandDispatcher.Dispatch(new UnassignUserFromCardCommand(boardId, CurrentUserId, columnId, cardId, userId));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpPost("{boardId:guid}/columns/{columnId:guid}/cards/{cardId:guid}/comments")]
        public IActionResult AddComment(Guid boardId, Guid columnId, Guid cardId, AddCommentRequest request)
        {
            var command = new AddCommentCommand(boardId, CurrentUserId, CurrentUserName, columnId, cardId, request.Text);
            var result = _commandDispatcher.Dispatch(command);
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return Ok(new { id = result.Data });
        }

        [HttpDelete("{boardId:guid}/columns/{columnId:guid}/cards/{cardId:guid}/comments/{commentId:guid}")]
        public IActionResult DeleteComment(Guid boardId, Guid columnId, Guid cardId, Guid commentId)
        {
            var result = _commandDispatcher.Dispatch(new DeleteCommentCommand(boardId, CurrentUserId, columnId, cardId, commentId));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpPost("seed-demo")]
        public IActionResult SeedDemo()
        {
            if (!_env.IsDevelopment()) return NotFound();

            var result = _commandDispatcher.Dispatch(new SeedDemoBoardCommand(CurrentUserId, CurrentUserName));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return Ok(new { id = result.Data });
        }
    }
}
