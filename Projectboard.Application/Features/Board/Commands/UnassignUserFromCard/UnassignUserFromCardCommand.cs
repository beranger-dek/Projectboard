using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.UnassignUserFromCard
{
    public class UnassignUserFromCardCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public Guid ColumnId { get; }
        public Guid CardId { get; }
        public Guid UserIdToUnassign { get; }

        public UnassignUserFromCardCommand(Guid boardId, Guid requestingUserId, Guid columnId, Guid cardId, Guid userIdToUnassign)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            ColumnId = columnId;
            CardId = cardId;
            UserIdToUnassign = userIdToUnassign;
        }
    }
}