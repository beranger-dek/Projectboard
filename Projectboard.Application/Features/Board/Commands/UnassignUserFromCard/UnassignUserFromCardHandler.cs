using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.UnassignUserFromCard
{
    public class UnassignUserFromCardHandler : ICommandHandler<UnassignUserFromCardCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public UnassignUserFromCardHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(UnassignUserFromCardCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (!board.HasAccess(command.RequestingUserId)) return BoardErrors.NotAMember;

            var column = board.Columns.FirstOrDefault(c => c.Id == command.ColumnId);
            if (column is null) return BoardErrors.ColumnNotFound;

            var card = column.Cards.FirstOrDefault(c => c.Id == command.CardId);
            if (card is null) return BoardErrors.CardNotFound;

            card.UnassignUser(command.UserIdToUnassign);
            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}