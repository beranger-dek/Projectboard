using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Queries.GetBoardById
{
    public class GetBoardByIdQuery : IQueryDefinition<Dtos.BoardDetailDto>
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }

        public GetBoardByIdQuery(Guid boardId, Guid requestingUserId)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
        }
    }
}