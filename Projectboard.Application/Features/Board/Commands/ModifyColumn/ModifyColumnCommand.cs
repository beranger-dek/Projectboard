using Projectboard.Tools.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace Projectboard.Application.Features.Board.Commands.ModifyColumn
{
    public class ModifyColumnCommand : ICommandDefinition
    {
        Guid BoardId { get; }
        Guid ColumnId { get; }
        Guid RequestingUserId { get; }
        string Title { get; }

        public ModifyColumnCommand(Guid boardId, Guid columnId, Guid requestingUserId, string title)
        {
            BoardId = boardId;
            ColumnId = columnId;
            RequestingUserId = requestingUserId;
            Title = title;
        }
    }
}
