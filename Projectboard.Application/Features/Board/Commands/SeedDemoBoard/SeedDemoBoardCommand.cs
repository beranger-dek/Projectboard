using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Commands.SeedDemoBoard
{
    public class SeedDemoBoardCommand : ICommandDefinition<Guid>
    {
        public Guid RequestingUserId { get; }
        public string RequestingUserName { get; }

        public SeedDemoBoardCommand(Guid requestingUserId, string requestingUserName)
        {
            RequestingUserId = requestingUserId;
            RequestingUserName = requestingUserName;
        }
    }
}