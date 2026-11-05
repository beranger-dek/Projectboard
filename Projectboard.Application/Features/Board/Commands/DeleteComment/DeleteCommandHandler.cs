using Projectboard.Application.Errors;
using Projectboard.Application.Interfaces;
using Projectboard.Tools.CommandQuerySeparation;
using Projectboard.Tools.Results;

namespace Projectboard.Application.Features.Board.Commands.DeleteComment
{
    public class DeleteCommentHandler : ICommandHandler<DeleteCommentCommand>
    {
        private readonly IBoardRepository _boardRepository;

        public DeleteCommentHandler(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public Result Handle(DeleteCommentCommand command)
        {
            var board = _boardRepository.GetById(command.BoardId);
            if (board is null) return BoardErrors.NotFound;
            if (!board.HasAccess(command.RequestingUserId)) return BoardErrors.NotAMember;

            var column = board.Columns.FirstOrDefault(c => c.Id == command.ColumnId);
            if (column is null) return BoardErrors.ColumnNotFound;

            var card = column.Cards.FirstOrDefault(c => c.Id == command.CardId);
            if (card is null) return BoardErrors.CardNotFound;

            var comment = card.Comments.FirstOrDefault(c => c.Id == command.CommentId);
            if (comment is null) return BoardErrors.CommentNotFound;
            if (comment.AuthorId != command.RequestingUserId) return BoardErrors.NotCommentAuthor;

            card.RemoveComment(command.CommentId);
            _boardRepository.SaveChanges();

            return Result.Success();
        }
    }
}