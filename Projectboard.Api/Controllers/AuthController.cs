using Microsoft.AspNetCore.Mvc;
using Projectboard.Application.Features.Auth.Commands.RegisterUser;
using Projectboard.Application.Features.Auth.Queries.Login;
using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;

        public AuthController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        public record RegisterRequest(string Name, string Email, string Password);
        public record LoginRequest(string Email, string Password);

        [HttpPost("register")]
        public IActionResult Register(RegisterRequest request)
        {
            var command = new RegisterUserCommand(request.Name, request.Email, request.Password);
            var result = _commandDispatcher.Dispatch(command);

            if (result.IsFailure) return BadRequest(new { code = result.Error.Code, message = result.Error.Description });
            return Ok(result.Data);
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var query = new LoginQuery(request.Email, request.Password);
            var result = _queryDispatcher.Dispatch(query);

            if (result.IsFailure) return Unauthorized(new { code = result.Error.Code, message = result.Error.Description });
            return Ok(result.Data);
        }
    }
}