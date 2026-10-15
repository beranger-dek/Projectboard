using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Domain.Entities
{
    public class ActivityEntry
    {
        public Guid Id { get; private set; }
        public Guid BoardId { get; private set; }
        public string Message { get; private set; } = string.Empty;
        public Guid AuthorId { get; private set; }
        public string AuthorName { get; private set; } = string.Empty; // denormalized snapshot, same reasoning as Comment
        public DateTime CreatedAt { get; private set; }

        private ActivityEntry() { } // EF Core

        private ActivityEntry(Guid id, Guid boardId, string message, Guid authorId, string authorName, DateTime createdAt)
        {
            Id = id;
            BoardId = boardId;
            Message = message;
            AuthorId = authorId;
            AuthorName = authorName;
            CreatedAt = createdAt;
        }

        public static ActivityEntry Create(Guid boardId, string message, Guid authorId, string authorName)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(message);
            ArgumentException.ThrowIfNullOrWhiteSpace(authorName);

            return new ActivityEntry(Guid.NewGuid(), boardId, message, authorId, authorName, DateTime.UtcNow);
        }
    }
}