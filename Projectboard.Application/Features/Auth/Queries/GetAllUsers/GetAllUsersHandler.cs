using Projectboard.Application.Dtos;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Users.Queries.GetAllUsers
{
    public class GetAllUsersHandler : IQueryHandler<GetAllUsersQuery, List<UserDto>>
    {
        private readonly IUserRepository _userRepository;

        public GetAllUsersHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public Result<List<UserDto>> Handle(GetAllUsersQuery query)
        {
            var users = _userRepository.GetAll()
                .Select(u => new UserDto(u.Id, u.Name, u.Email, u.AvatarColor, u.EmailNotificationsEnabled))
                .ToList();

            return Result<List<UserDto>>.Success(users);
        }
    }
}