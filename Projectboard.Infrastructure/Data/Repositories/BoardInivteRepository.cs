using Microsoft.EntityFrameworkCore;
using Projectboard.Application.Interfaces;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Repositories
{
    public class BoardInviteRepository : IBoardInviteRepository
    {
        private readonly AppDbContext _db;

        public BoardInviteRepository(AppDbContext db)
        {
            _db = db;
        }

        public BoardInvite? GetById(Guid id) => _db.BoardInvites.FirstOrDefault(i => i.Id == id);

        public IReadOnlyCollection<BoardInvite> GetPendingForUser(Guid userId) =>
            _db.BoardInvites.Where(i => i.InvitedUserId == userId && i.Status == InviteStatus.Pending).ToList();

        public bool HasPendingInvite(Guid boardId, Guid userId) =>
            _db.BoardInvites.Any(i => i.BoardId == boardId && i.InvitedUserId == userId && i.Status == InviteStatus.Pending);

        public void Add(BoardInvite invite) => _db.BoardInvites.Add(invite);

        public void SaveChanges() => _db.SaveChanges();
    }
}