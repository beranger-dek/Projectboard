using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.CreateBoardInvite
{
    public class CreateBoardInviteCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public string InviteeEmail { get; }

        public CreateBoardInviteCommand(Guid boardId, Guid requestingUserId, string inviteeEmail)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            InviteeEmail = inviteeEmail;
        }
    }
}