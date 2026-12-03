using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projectboard.Application.Features.Users.Queries.GetAllUsers;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Application.Features.Users.Commands.UpdateProfile;
using Projectboard.Application.Features.Users.Commands.UpdateNotificationPreferences;
using Projectboard.Application.Features.Users.Queries.GetUpcomingCardsForUser;
using System.Security.Claims;

namespace Projectboard.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IQueryDispatcher _queryDispatcher;
        private readonly ICommandDispatcher _commandDispatcher;

        public UsersController(IQueryDispatcher queryDispatcher, ICommandDispatcher commandDispatcher)
        {
            _queryDispatcher = queryDispatcher;
            _commandDispatcher = commandDispatcher;
        }

        private Guid CurrentUserId =>
            Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub")!.Value);

        public record UpdateProfileRequest(string Name, string AvatarColor);

        [HttpPatch("me")]
        public IActionResult UpdateProfile(UpdateProfileRequest request)
        {
            var result = _commandDispatcher.Dispatch(new UpdateProfileCommand(CurrentUserId, request.Name, request.AvatarColor));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        public record UpdateNotificationPreferencesRequest(bool EmailNotificationsEnabled);

        [HttpPatch("me/notifications")]
        public IActionResult UpdateNotificationPreferences(UpdateNotificationPreferencesRequest request)
        {
            var result = _commandDispatcher.Dispatch(new UpdateNotificationPreferencesCommand(CurrentUserId, request.EmailNotificationsEnabled));
            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return NoContent();
        }

        [HttpGet("me/upcoming-cards")]
        public IActionResult GetUpcomingCards()
        {
            var result = _queryDispatcher.Dispatch(new GetUpcomingCardsForUserQuery(CurrentUserId));
            return Ok(result.Data);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _queryDispatcher.Dispatch(new GetAllUsersQuery());
            return Ok(result.Data);
        }
    }
}