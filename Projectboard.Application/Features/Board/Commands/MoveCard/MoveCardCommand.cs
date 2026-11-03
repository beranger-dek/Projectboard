using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.MoveCard
{
    public class MoveCardCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public string RequestingUserName { get; }
        public Guid CardId { get; }
        public Guid SourceColumnId { get; }
        public Guid TargetColumnId { get; }
        public int TargetIndex { get; }

        public MoveCardCommand(Guid boardId, Guid requestingUserId, Guid cardId, Guid sourceColumnId, Guid targetColumnId,
            int targetIndex, string requestingUserName)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            CardId = cardId;
            SourceColumnId = sourceColumnId;
            TargetColumnId = targetColumnId;
            TargetIndex = targetIndex;
            RequestingUserName = requestingUserName;
        }
    }
}