using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.DeleteCard
{
    public class DeleteCardCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public string RequestingUserName { get; }
        public Guid ColumnId { get; }
        public Guid CardId { get; }

        public DeleteCardCommand(Guid boardId, Guid requestingUserId, Guid columnId, Guid cardId, string requestingUserName)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            ColumnId = columnId;
            CardId = cardId;
            RequestingUserName = requestingUserName;
        }
    }
}