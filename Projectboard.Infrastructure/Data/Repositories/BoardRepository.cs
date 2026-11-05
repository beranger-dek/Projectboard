using Microsoft.EntityFrameworkCore;
using Projectboard.Application.Interfaces;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Repositories
{
    public class BoardRepository : IBoardRepository
    {
        private readonly AppDbContext _db;

        public BoardRepository(AppDbContext db)
        {
            _db = db;
        }

        public Board? GetById(Guid id) =>
            _db.Boards
                .Include(b => b.Members)
                .Include(b => b.Columns).ThenInclude(c => c.Cards).ThenInclude(c => c.Assignments)
                .Include(b => b.Columns).ThenInclude(c => c.Cards).ThenInclude(c => c.Comments)
                .Include(b => b.Activity)
                .FirstOrDefault(b => b.Id == id);

        public IReadOnlyCollection<Board> GetBoardsForUser(Guid userId) =>
            _db.Boards
                .Include(b => b.Members)
                .Include(b => b.Columns).ThenInclude(c => c.Cards)
                .Where(b => b.Members.Any(m => m.UserId == userId))
                .ToList();

        public void Add(Board board) => _db.Boards.Add(board);

        public void Remove(Board board) => _db.Boards.Remove(board);

        public void SaveChanges() => _db.SaveChanges();
    }
}