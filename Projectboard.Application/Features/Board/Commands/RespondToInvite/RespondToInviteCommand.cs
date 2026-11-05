using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.RespondToInvite
{
    public class RespondToInviteCommand : ICommandDefinition
    {
        public Guid InviteId { get; }
        public Guid RequestingUserId { get; }
        public bool Accept { get; }

        public RespondToInviteCommand(Guid inviteId, Guid requestingUserId, bool accept)
        {
            InviteId = inviteId;
            RequestingUserId = requestingUserId;
            Accept = accept;
        }
    }
}