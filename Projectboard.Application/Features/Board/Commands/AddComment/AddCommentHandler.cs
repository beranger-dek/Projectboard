using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.AddComment
{
    public class AddCommentHandler : ICommandHandler<AddCommentCommand, Guid>
    {
        private readonly IBoardRepository _boardRepository;

        public AddCommentHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result<Guid> Handle(AddCommentCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (!board.HasAccess(command.RequestingUserId)) return BoardErrors.NotAMember;

            var column = board.Columns.FirstOrDefault(c => c.Id == command.ColumnId);
            if (column is null) return BoardErrors.ColumnNotFound;

            var card = column.Cards.FirstOrDefault(c => c.Id == command.CardId);
            if (card is null) return BoardErrors.CardNotFound;

            var comment = card.AddComment(command.RequestingUserId, command.RequestingUserName, command.Text);
            board.LogActivity($"commented on \"{card.Title}\"", command.RequestingUserId, command.RequestingUserName);

            _boardRepository.SaveChanges();

            return Result<Guid>.Success(comment.Id);
        }
    }
}