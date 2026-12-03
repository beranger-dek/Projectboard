using Projectboard.Application.Dtos;
using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Queries.GetBoardMembers
{
    public class GetBoardMembersHandler : IQueryHandler<GetBoardMembersQuery, List<UserDto>>
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IUserRepository _userRepository;

        public GetBoardMembersHandler(IBoardRepository boardRepository, IUserRepository userRepository)
        {
            _boardRepository = boardRepository;
            _userRepository = userRepository;
        }

        public Result<List<UserDto>> Handle(GetBoardMembersQuery query)
        {
            var board = _boardRepository.GetById(query.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (!board.HasAccess(query.RequestingUserId)) return BoardErrors.NotAMember;

            var members = board.Members
                .Select(m => _userRepository.GetById(m.UserId))
                .Where(u => u is not null)
                .Select(u => new UserDto(u!.Id, u.Name, u.Email, u.AvatarColor, u.EmailNotificationsEnabled))
                .ToList();

            return Result<List<UserDto>>.Success(members);
        }
    }
}