using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Projectboard.Application.Features.Users.Queries.GetAllUsers;
using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IQueryDispatcher _queryDispatcher;

        public UsersController(IQueryDispatcher queryDispatcher)
        {
            _queryDispatcher = queryDispatcher;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _queryDispatcher.Dispatch(new GetAllUsersQuery());
            return Ok(result.Data);
        }
    }
}