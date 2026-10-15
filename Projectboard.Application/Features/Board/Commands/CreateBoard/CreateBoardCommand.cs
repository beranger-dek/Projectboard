using Projectboard.Tools.CommandQuerySeparation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Features.Board.Commands.CreateBoard
{
    public class CreateBoardCommand : ICommandDefinition<Guid>
    {
        public string Name { get; }
        public Guid OwnerId { get; }

        public CreateBoardCommand(string name, Guid ownerId)
        {
            Name = name;
            OwnerId = ownerId;
        }
    }
}