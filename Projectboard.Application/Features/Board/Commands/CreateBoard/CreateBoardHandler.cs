using Projectboard.Application.Interfaces;
using BoardEntity = Projectboard.Domain.Entities;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.CreateBoard
{
    public class CreateBoardHandler : ICommandHandler<CreateBoardCommand, Guid>
    {
        private readonly IBoardRepository _boardRepository;

        public CreateBoardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result<Guid> Handle(CreateBoardCommand command)
        {
            var board = BoardEntity.Board.Create(command.Name, command.OwnerId);

            _boardRepository.Add(board);
            _boardRepository.SaveChanges();

            return Result<Guid>.Success(board.Id);
        }
    }
}