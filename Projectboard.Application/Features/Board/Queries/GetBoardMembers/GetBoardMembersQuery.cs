using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Queries.GetBoardMembers
{
    public class GetBoardMembersQuery : IQueryDefinition<List<Dtos.UserDto>>
    {
        public Guid BoardId { get; }
        public Guid RequestingUserId { get; }

        public GetBoardMembersQuery(Guid boardId, Guid requestingUserId)
        {
            BoardId = boardId;
            RequestingUserId = requestingUserId;
        }
    }
}