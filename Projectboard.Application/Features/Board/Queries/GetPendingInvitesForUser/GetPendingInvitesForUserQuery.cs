using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Board.Queries.GetPendingInvitesForUser
{
    public class GetPendingInvitesForUserQuery : IQueryDefinition<List<Dtos.InviteDto>>
    {
        public Guid UserId { get; }

        public GetPendingInvitesForUserQuery(Guid userId)
        {
            UserId = userId;
        }
    }
}