using Projectboard.Tools.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Board.Commands.DeleteBoard
{
    public class DeleteBoardCommand : ICommandDefinition
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }

        public DeleteBoardCommand(Guid boardId, Guid requestingUserId)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
        }
    }
}
