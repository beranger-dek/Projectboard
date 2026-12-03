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
        private readonly IEmailSender _emailSender;

        public CreateBoardInviteHandler(
            IBoardRepository boardRepository,
            IUserRepository userRepository,
            IBoardInviteRepository inviteRepository,
            IEmailSender emailSender)
        {
            _boardRepository = boardRepository;
            _userRepository = userRepository;
            _inviteRepository = inviteRepository;
            _emailSender = emailSender;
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

            if (invitee.EmailNotificationsEnabled)
            {
                var inviter = _userRepository.GetById(command.RequestingUserId);
                var inviterName = inviter?.Name ?? "Someone";

                _emailSender.Send(
                    invitee.Email,
                    invitee.Name,
                    $"{inviterName} invited you to the board \"{board.Name}\"",
                    $"Hi {invitee.Name},\n\n{inviterName} invited you to collaborate on the board \"{board.Name}\" on ProjectBoard.\nOpen your mailbox in the app to accept or decline this invite.\n\n— ProjectBoard");
            }

            return Result.Success();
        }
    }
}