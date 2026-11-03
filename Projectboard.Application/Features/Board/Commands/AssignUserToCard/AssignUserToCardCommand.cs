using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.AssignUserToCard
{
    public class AssignUserToCardCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public Guid ColumnId { get; }
        public Guid CardId { get; }
        public Guid UserIdToAssign { get; }

        public AssignUserToCardCommand(Guid boardId, Guid requestingUserId, Guid columnId, Guid cardId, Guid userIdToAssign)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            ColumnId = columnId;
            CardId = cardId;
            UserIdToAssign = userIdToAssign;
        }
    }
}