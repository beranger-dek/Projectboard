using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.RenameBoard
{
    public class RenameBoardHandler : ICommandHandler<RenameBoardCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public RenameBoardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(RenameBoardCommand command)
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

            board.Rename(command.NewName);
            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}