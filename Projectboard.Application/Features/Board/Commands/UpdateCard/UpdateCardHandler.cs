using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.UpdateCard
{
    public class UpdateCardHandler : ICommandHandler<UpdateCardCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public UpdateCardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(UpdateCardCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (!board.HasAccess(command.RequestingUserId)) return BoardErrors.NotAMember;

            var column = board.Columns.FirstOrDefault(c => c.Id == command.ColumnId);
            if (column is null) return BoardErrors.ColumnNotFound;

            var card = column.Cards.FirstOrDefault(c => c.Id == command.CardId);
            if (card is null) return BoardErrors.CardNotFound;

            if (command.Title is not null) card.UpdateTitle(command.Title);
            if (command.Description is not null) card.UpdateDescription(command.Description);
            if (command.DueDateProvided) card.SetDueDate(command.DueDate); // handles both "set a date" and "clear it to null"
            if (command.Priority.HasValue) card.SetPriority(command.Priority.Value);
            if (command.ColorId is not null) card.SetColor(command.ColorId);

            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}