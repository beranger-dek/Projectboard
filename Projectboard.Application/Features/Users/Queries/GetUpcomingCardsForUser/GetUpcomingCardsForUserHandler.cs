using Projectboard.Application.Dtos;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Users.Queries.GetUpcomingCardsForUser
{
    // Flattens every card with a due date, across every board the user is a member of,
    // for the "My Tasks" calendar view. Reuses the same repository call the board-list
    // query already uses, so there is no extra round trip beyond what's already paid for.
    public class GetUpcomingCardsForUserHandler : IQueryHandler<GetUpcomingCardsForUserQuery, List<UpcomingCardDto>>
    {
        private readonly IBoardRepository _boardRepository;

        public GetUpcomingCardsForUserHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result<List<UpcomingCardDto>> Handle(GetUpcomingCardsForUserQuery query)
        {
            var boards = _boardRepository.GetBoardsForUser(query.UserId);

            var cards = boards
                .SelectMany(board => board.Columns.Select(column => (board, column)))
                .SelectMany(bc => bc.column.Cards
                    .Where(card => card.DueDate.HasValue)
                    .Select(card => new UpcomingCardDto(
                        card.Id,
                        bc.board.Id,
                        bc.board.Name,
                        bc.column.Id,
                        bc.column.Title,
                        card.Title,
                        card.DueDate!.Value,
                        card.Priority.ToString())))
                .OrderBy(dto => dto.DueDate)
                .ToList();

            return Result<List<UpcomingCardDto>>.Success(cards);
        }
    }
}
