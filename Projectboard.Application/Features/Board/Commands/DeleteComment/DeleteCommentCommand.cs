using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.DeleteComment
{
    public class DeleteCommentCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public Guid ColumnId { get; }
        public Guid CardId { get; }
        public Guid CommentId { get; }

        public DeleteCommentCommand(Guid boardId, Guid requestingUserId, Guid columnId, Guid cardId, Guid commentId)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            ColumnId = columnId;
            CardId = cardId;
            CommentId = commentId;
        }
    }
}