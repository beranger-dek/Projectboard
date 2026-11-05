using Projectboard.Application.Dtos;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Queries.GetPendingInvitesForUser
{
    public class GetPendingInvitesForUserHandler : IQueryHandler<GetPendingInvitesForUserQuery, List<InviteDto>>
    {
        private readonly IBoardInviteRepository _inviteRepository;
        private readonly IBoardRepository _boardRepository;
        private readonly IUserRepository _userRepository;

        public GetPendingInvitesForUserHandler(
            IBoardInviteRepository inviteRepository,
            IBoardRepository boardRepository,
            IUserRepository userRepository)
        {
            _inviteRepository = inviteRepository;
            _boardRepository = boardRepository;
            _userRepository = userRepository;
        }

        public Result<List<InviteDto>> Handle(GetPendingInvitesForUserQuery query)
        {
            var invites = _inviteRepository.GetPendingForUser(query.UserId);

            var dtos = invites.Select(i =>
            {
                var board = _boardRepository.GetById(i.BoardId);
                var inviter = _userRepository.GetById(i.InvitedByUserId);
                return new InviteDto(
                    i.Id,
                    i.BoardId,
                    board?.Name ?? "Unknown board",
                    inviter?.Name ?? "Unknown",
                    i.CreatedAt
                );
            }).ToList();

            return Result<List<InviteDto>>.Success(dtos);
        }
    }
}