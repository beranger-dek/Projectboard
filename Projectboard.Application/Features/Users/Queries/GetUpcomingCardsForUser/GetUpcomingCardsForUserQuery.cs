using Projectboard.Application.Dtos;
using Projectboard.Tools.CommandQuerySeparation;

namespace Projectboard.Application.Features.Users.Queries.GetUpcomingCardsForUser
{
    public class GetUpcomingCardsForUserQuery : IQueryDefinition<List<UpcomingCardDto>>
    {
        public Guid UserId { get; }

        public GetUpcomingCardsForUserQuery(Guid userId)
        {
            UserId = userId;
        }
    }
}
