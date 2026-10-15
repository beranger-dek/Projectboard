using Projectboard.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Application.Interfaces
{
    public interface IUserRepository
    {
        User? GetById(Guid id);
        User? GetByEmail(string email);
        IReadOnlyCollection<User> GetAll();
        void Add(User user);
        void SaveChanges();
    }
}