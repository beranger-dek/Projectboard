using Projectboard.Application.Dtos;
using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Domain.Entities;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Queries.GetBoardById
{
    public class GetBoardByIdHandler : IQueryHandler<GetBoardByIdQuery, BoardDetailDto>
    {
        private readonly IBoardRepository _boardRepository;

        public GetBoardByIdHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result<BoardDetailDto> Handle(GetBoardByIdQuery query)
        {
            var board = _boardRepository.GetById(query.BoardId);
            if (board is null)
            {
                return BoardErrors.NotFound;
            }

            if (!board.HasAccess(query.RequestingUserId))
            {
                return BoardErrors.NotAMember;
            }

            var dto = new BoardDetailDto(
                board.Id,
                board.Name,
                board.Columns
                    .OrderBy(c => c.Order)
                    .Select(c => new ColumnDto(
                        c.Id,
                        c.Title,
                        c.Order,
                        c.IsFixed,
                        c.Cards
                            .OrderBy(card => card.Order)
                            .Select(card => new CardDto(
                                card.Id,
                                card.Title,
                                card.Description,
                                card.DueDate,
                                card.Priority.ToString(),
                                card.ColorId,
                                card.Order,
                                card.Assignments.Select(a => a.UserId).ToList(),
                                card.Comments.Select(cm => new CommentDto(
                                    cm.Id, cm.AuthorId, cm.AuthorName, cm.Text, cm.CreatedAt
                                )).ToList()
                            )).ToList()
                    )).ToList(),
                board.Activity
                    .Select(a => new ActivityEntryDto(a.Id, a.Message, a.AuthorId, a.AuthorName, a.CreatedAt))
                    .ToList()
            );

            return Result<BoardDetailDto>.Success(dto);
        }
    }
}