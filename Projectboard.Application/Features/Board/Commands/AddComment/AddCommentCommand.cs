using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.AddComment
{
    public class AddCommentCommand : ICommandDefinition<Guid>
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public string RequestingUserName { get; }
        public Guid ColumnId { get; }
        public Guid CardId { get; }
        public string Text { get; }

        public AddCommentCommand(Guid boardId, Guid requestingUserId, string requestingUserName, Guid columnId, Guid cardId, string text)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            RequestingUserName = requestingUserName;
            ColumnId = columnId;
            CardId = cardId;
            Text = text;
        }
    }
}