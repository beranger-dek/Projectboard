using Projectboard.Application.Errors;
using Projectboard.Application.Features.Board.Commands.RenameBoard;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.DeleteBoard
{
    public class DeleteBoardHandler : ICommandHandler<DeleteBoardCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public DeleteBoardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(DeleteBoardCommand command)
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

            _boardRepository.Remove(board);
            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}
