using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.AddColumn
{
    public class AddColumnHandler : ICommandHandler<AddColumnCommand, Guid>
    {
        private readonly IBoardRepository _boardRepository;

        public AddColumnHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result<Guid> Handle(AddColumnCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (board.OwnerId != command.RequestingUserId) return BoardErrors.NotOwner;

            var regularColumnCount = board.Columns.Count(c => !c.IsFixed);
            if (regularColumnCount >= 4) return BoardErrors.ColumnLimitReached;

            var column = board.AddColumn(command.Title);
            board.LogActivity($"created column \"{command.Title}\"", command.RequestingUserId, command.RequestingUserName, "");

            _boardRepository.SaveChanges();

            return Result<Guid>.Success(column.Id);
        }
    }
}