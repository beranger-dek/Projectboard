using Microsoft.EntityFrameworkCore;
using Projectboard.Application.Interfaces;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public User? GetById(Guid id) => _db.Users.FirstOrDefault(u => u.Id == id);

        public User? GetByEmail(string email) =>
            _db.Users.FirstOrDefault(u => u.Email == email);

        public IReadOnlyCollection<User> GetAll() => _db.Users.ToList();

        public void Add(User user) => _db.Users.Add(user);

        public void SaveChanges() => _db.SaveChanges();
    }
}