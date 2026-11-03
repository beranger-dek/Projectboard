using Projectboard.Tools.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Board.Commands.AddColumn
{
    public class AddColumnCommand : ICommandDefinition<Guid>
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }
        public string RequestingUserName { get; }
        public string Title { get; }

        public AddColumnCommand(Guid boardId, Guid requestingUserId, string title, string requestingUserName)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
            Title = title;
            RequestingUserName = requestingUserName;
        }
    }
}
