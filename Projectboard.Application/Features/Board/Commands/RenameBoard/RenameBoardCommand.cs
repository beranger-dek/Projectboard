using Projectboard.Tools.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Board.Commands.RenameBoard
{
    public class RenameBoardCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public string NewName { get; }

        public RenameBoardCommand(Guid boardId, Guid requestingUserId, string newName)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            NewName = newName;
        }
    }
}