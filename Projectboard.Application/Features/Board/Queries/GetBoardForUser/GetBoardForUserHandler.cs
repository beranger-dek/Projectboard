using Projectboard.Application.Dtos;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Queries.GetBoardForUser
{
    public class GetBoardsForUserHandler : IQueryHandler<GetBoardsForUserQuery, List<BoardSummaryDto>>
    {
        private readonly IBoardRepository _boardRepository;

        public GetBoardsForUserHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result<List<BoardSummaryDto>> Handle(GetBoardsForUserQuery query)
        {
            var boards = _boardRepository.GetBoardsForUser(query.OwnerId);

            var dtos = boards.Select(b => new BoardSummaryDto(
                b.Id,
                b.Name,
                b.Columns.Count,
                b.Columns.Sum(c => c.Cards.Count),
                b.CreatedAt
            )).ToList();

            return Result<List<BoardSummaryDto>>.Success(dtos);
        }
    }
}