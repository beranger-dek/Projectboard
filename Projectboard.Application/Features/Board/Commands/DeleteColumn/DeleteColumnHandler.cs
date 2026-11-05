using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.DeleteColumn
{
    public class DeleteColumnHandler : ICommandHandler<DeleteColumnCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public DeleteColumnHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(DeleteColumnCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (!board.HasAccess(command.RequestingUserId)) return BoardErrors.NotAMember;

            var column = board.Columns.FirstOrDefault(c => c.Id == command.ColumnId);
            if (column is null) return BoardErrors.ColumnNotFound;
            if (column.IsFixed) return BoardErrors.CannotModifyFixedColumn;

            board.RemoveColumn(command.ColumnId);
            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}