using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.AssignUserToCard
{
    public class AssignUserToCardHandler : ICommandHandler<AssignUserToCardCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public AssignUserToCardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(AssignUserToCardCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (!board.HasAccess(command.RequestingUserId)) return BoardErrors.NotAMember;

            var column = board.Columns.FirstOrDefault(c => c.Id == command.ColumnId);
            if (column is null) return BoardErrors.ColumnNotFound;

            var card = column.Cards.FirstOrDefault(c => c.Id == command.CardId);
            if (card is null) return BoardErrors.CardNotFound;

            card.AssignUser(command.UserIdToAssign);
            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}