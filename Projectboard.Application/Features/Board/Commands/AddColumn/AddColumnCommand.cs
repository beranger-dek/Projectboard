using Projectboard.Tools.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Board.Commands.AddColumn
{
    public class AddColumnCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public string ColumnName { get; }

        public AddColumnCommand(Guid boardId, Guid requestingUserId, string columnName)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            ColumnName = columnName;
        }
    }
}
