using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.DeleteColumn
{
    public class DeleteColumnCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public Guid ColumnId { get; }

        public DeleteColumnCommand(Guid boardId, Guid requestingUserId, Guid columnId)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            ColumnId = columnId;
        }
    }
}