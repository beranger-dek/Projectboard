using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Queries.GetBoardForUser
{
    public class GetBoardsForUserQuery : IQueryDefinition<List<Dtos.BoardSummaryDto>>
    {
        public Guid OwnerId { get; }

        public GetBoardsForUserQuery(Guid ownerId)
        {
            OwnerId = ownerId;
        }
    }
}