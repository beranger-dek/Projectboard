using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.AddColumn
{
    public class AddColumnHandler : ICommandHandler<AddColumnCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public AddColumnHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(AddColumnCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null)
            {
                return BoardErrors.NotFound;
            }
            if (board.OwnerId != command.RequestingUserId)
            {
                return BoardErrors.NotOwner;
            }

            if (board.Columns.Count(c => !c.IsFixed) >= 4)
            {
                return BoardErrors.ColumnLimitReached;
            }

            board.AddColumn(command.ColumnName);
            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}
