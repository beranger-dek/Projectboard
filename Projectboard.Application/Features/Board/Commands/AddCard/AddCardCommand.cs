using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.AddCard
{
    public class AddCardCommand : ICommandDefinition<Guid>
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public string RequestingUserName { get; }
        public Guid ColumnId { get; }
        public string Title { get; }

        public AddCardCommand(Guid boardId, Guid requestingUserId, Guid columnId, string title, string requestingUserName)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            RequestingUserName = requestingUserName;
            ColumnId = columnId;
            Title = title;
        }
    }
}