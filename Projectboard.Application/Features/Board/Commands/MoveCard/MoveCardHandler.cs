using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.MoveCard
{
    public class MoveCardHandler : ICommandHandler<MoveCardCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public MoveCardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(MoveCardCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (board.OwnerId != command.RequestingUserId) return BoardErrors.NotOwner;

            var sourceColumn = board.Columns.FirstOrDefault(c => c.Id == command.SourceColumnId);
            if (sourceColumn is null) return BoardErrors.ColumnNotFound;

            var targetColumn = board.Columns.FirstOrDefault(c => c.Id == command.TargetColumnId);
            if (targetColumn is null) return BoardErrors.ColumnNotFound;

            var card = sourceColumn.Cards.FirstOrDefault(c => c.Id == command.CardId);
            if (card is null) return BoardErrors.CardNotFound;

            sourceColumn.TakeCardOut(card);
            targetColumn.InsertCard(card, command.TargetIndex);

            if (sourceColumn.Id != targetColumn.Id)
            {
                board.LogActivity($"moved \"{card.Title}\" from {sourceColumn.Title} to {targetColumn.Title}",
                    command.RequestingUserId, command.RequestingUserName, "");
            }

            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}