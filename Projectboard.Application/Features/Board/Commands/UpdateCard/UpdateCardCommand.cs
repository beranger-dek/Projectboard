using Projectboard.Domain.Entities;
using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.UpdateCard
{
    public class UpdateCardCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public Guid ColumnId { get; }
        public Guid CardId { get; }

        public string? Title { get; }
        public string? Description { get; }

        public bool DueDateProvided { get; }
        public DateTime? DueDate { get; }

        public Priority? Priority { get; }
        public string? ColorId { get; }

        public UpdateCardCommand(
            Guid boardId, Guid requestingUserId, Guid columnId, Guid cardId,
            string? title = null, string? description = null,
            bool dueDateProvided = false, DateTime? dueDate = null,
            Priority? priority = null, string? colorId = null)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            ColumnId = columnId;
            CardId = cardId;
            Title = title;
            Description = description;
            DueDateProvided = dueDateProvided;
            DueDate = dueDate;
            Priority = priority;
            ColorId = colorId;
        }
    }
}