using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.RenameColumn
{
    public class RenameColumnCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public Guid ColumnId { get; }
        public string Title { get; }

        public RenameColumnCommand(Guid boardId, Guid requestingUserId, Guid columnId, string title)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            ColumnId = columnId;
            Title = title;
        }
    }
}