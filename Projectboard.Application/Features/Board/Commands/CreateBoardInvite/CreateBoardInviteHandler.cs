using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Domain.Entities;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.CreateBoardInvite
{
    public class CreateBoardInviteHandler : ICommandHandler<CreateBoardInviteCommand>
    {
        private readonly IBoardRepository _boardRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBoardInviteRepository _inviteRepository;

        public CreateBoardInviteHandler(
            IBoardRepository boardRepository,
            IUserRepository userRepository,
            IBoardInviteRepository inviteRepository)
        {
            _boardRepository = boardRepository;
            _userRepository = userRepository;
            _inviteRepository = inviteRepository;
        }

        public Result Handle(CreateBoardInviteCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (!board.IsOwner(command.RequestingUserId)) return BoardErrors.NotOwner;

            var invitee = _userRepository.GetByEmail(command.InviteeEmail);
            if (invitee is null) return InviteErrors.UserNotFound;

            if (board.HasAccess(invitee.Id)) return InviteErrors.AlreadyMember;
            if (_inviteRepository.HasPendingInvite(board.Id, invitee.Id)) return InviteErrors.AlreadyInvited;

            var invite = BoardInvite.Create(board.Id, invitee.Id, command.RequestingUserId);
            _inviteRepository.Add(invite);
            _inviteRepository.SaveChanges();

            return Result.Success();
        }
    }
}