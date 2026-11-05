using System;
using System.Collections.Generic;
using System.Text;
using Projectboard.Domain.Entities;

namespace Projectboard.Application.Interfaces
{
    public interface IBoardRepository
    {
        Board? GetById(Guid id);
        IReadOnlyCollection<Board> GetBoardsForUser(Guid userId);
        void Add(Board board);
        void Remove(Board board);
        void SaveChanges();
    }
}