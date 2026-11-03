using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.AddCard
{
    public class AddCardHandler : ICommandHandler<AddCardCommand, Guid>
    {
        private readonly IBoardRepository _boardRepository;

        public AddCardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result<Guid> Handle(AddCardCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (board.OwnerId != command.RequestingUserId) return BoardErrors.NotOwner;


            var column = board.Columns.FirstOrDefault(c => c.Id == command.ColumnId);
            if (column is null) return BoardErrors.ColumnNotFound;

            var card = column.AddCard(command.Title);
            board.LogActivity($"added \"{command.Title}\" to {column.Title}", command.RequestingUserId, command.RequestingUserName, "");

            _boardRepository.SaveChanges();

            return Result<Guid>.Success(card.Id);
        }
    }
}