using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Domain.Entities
{
    public class Comment
    {
        public Guid Id { get; private set; }
        public Guid CardId { get; private set; }
        public Guid AuthorId { get; private set; }
        public string AuthorName { get; private set; } = string.Empty; // denormalized snapshot, so renaming a user later doesn't rewrite history
        public string Text { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        private Comment() { } // EF Core

        private Comment(Guid id, Guid cardId, Guid authorId, string authorName, string text, DateTime createdAt)
        {
            Id = id;
            CardId = cardId;
            AuthorId = authorId;
            AuthorName = authorName;
            Text = text;
            CreatedAt = createdAt;
        }

        public static Comment Create(Guid cardId, Guid authorId, string authorName, string text)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(authorName);
            ArgumentException.ThrowIfNullOrWhiteSpace(text);

            return new Comment(Guid.NewGuid(), cardId, authorId, authorName, text, DateTime.UtcNow);
        }
    }
}