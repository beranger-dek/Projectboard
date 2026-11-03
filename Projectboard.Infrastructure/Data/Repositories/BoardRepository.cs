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
                .Include(b => b.Columns).ThenInclude(c => c.Cards).ThenInclude(c => c.Assignments)
                .Include(b => b.Columns).ThenInclude(c => c.Cards).ThenInclude(c => c.Comments)
                .Include(b => b.Activity)
                .FirstOrDefault(b => b.Id == id);

        public IReadOnlyCollection<Board> GetByOwnerId(Guid ownerId) =>
            _db.Boards
                .Include(b => b.Columns).ThenInclude(c => c.Cards)
                .Where(b => b.OwnerId == ownerId)
                .ToList();

        public void Add(Board board) => _db.Boards.Add(board);

        public void Remove(Board board) => _db.Boards.Remove(board);

        public void SaveChanges() => _db.SaveChanges();
    }
}