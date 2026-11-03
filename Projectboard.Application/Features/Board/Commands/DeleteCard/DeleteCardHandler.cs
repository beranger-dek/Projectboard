using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.DeleteCard
{
    public class DeleteCardHandler : ICommandHandler<DeleteCardCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public DeleteCardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(DeleteCardCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (board.OwnerId != command.RequestingUserId) return BoardErrors.NotOwner;

            var column = board.Columns.FirstOrDefault(c => c.Id == command.ColumnId);
            if (column is null) return BoardErrors.ColumnNotFound;

            var card = column.Cards.FirstOrDefault(c => c.Id == command.CardId);
            if (card is null) return BoardErrors.CardNotFound;

            column.RemoveCard(command.CardId);
            board.LogActivity($"deleted \"{card.Title}\" from {column.Title}", command.RequestingUserId, command.RequestingUserName, "");

            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}