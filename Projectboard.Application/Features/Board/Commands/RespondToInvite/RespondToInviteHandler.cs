using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Domain.Entities;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.RespondToInvite
{
    public class RespondToInviteHandler : ICommandHandler<RespondToInviteCommand>
    {
        private readonly IBoardInviteRepository _inviteRepository;
        private readonly IBoardRepository _boardRepository;

        public RespondToInviteHandler(IBoardInviteRepository inviteRepository, IBoardRepository boardRepository)
        {
            _inviteRepository = inviteRepository;
            _boardRepository = boardRepository;
        }

        public Result Handle(RespondToInviteCommand command)
        {
            var invite = _inviteRepository.GetById(command.InviteId);
            if (invite is null) return InviteErrors.NotFound;
            if (invite.InvitedUserId != command.RequestingUserId) return InviteErrors.NotYours;

            if (command.Accept)
            {
                var board = _boardRepository.GetById(invite.BoardId);
                if (board is null) return BoardErrors.NotFound;

                invite.Accept();
                board.AddMember(invite.InvitedUserId, BoardRole.Member);
                _boardRepository.SaveChanges();
            }
            else
            {
                invite.Decline();
            }

            _inviteRepository.SaveChanges();

            return Result.Success();
        }
    }
}