using Projectboard.Domain.Entities;

namespace Projectboard.Application.Interfaces
{
    public interface IBoardInviteRepository
    {
        BoardInvite? GetById(Guid id);
        IReadOnlyCollection<BoardInvite> GetPendingForUser(Guid userId);
        bool HasPendingInvite(Guid boardId, Guid userId);
        void Add(BoardInvite invite);
        void SaveChanges();
    }
}