using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Projectboard.Domain.Entities
{
    public enum Priority
    {
        Low,
        Medium,
        High
    }

    public class Card
    {
        private readonly List<CardAssignment> _assignments = new();
        private readonly List<Comment> _comments = new();

        public Guid Id { get; private set; }
        public Guid ColumnId { get; private set; }
        public string Title { get; private set; } = "New card";
        public string Description { get; private set; } = string.Empty;
        public DateTime? DueDate { get; private set; }
        public Priority Priority { get; private set; } = Priority.Medium;
        public string ColorId { get; private set; } = "none";
        public int Order { get; private set; }

        public IReadOnlyCollection<CardAssignment> Assignments => _assignments.AsReadOnly();
        public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

        private Card() { } // EF Core

        private Card(Guid id, Guid columnId, string title, int order)
        {
            Id = id;
            ColumnId = columnId;
            Title = title;
            Order = order;
        }

        public static Card Create(Guid columnId, string title, int order)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            return new Card(Guid.NewGuid(), columnId, title, order);
        }

        public void UpdateTitle(string title)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            Title = title;
        }

        public void UpdateDescription(string description)
        {
            Description = description ?? string.Empty;
        }

        public void SetDueDate(DateTime? dueDate)
        {
            DueDate = dueDate;
        }

        public void SetPriority(Priority priority)
        {
            Priority = priority;
        }

        public void SetColor(string colorId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(colorId);
            ColorId = colorId;
        }

        internal void SetOrder(int order)
        {
            Order = order;
        }

        internal void MoveToColumn(Guid columnId)
        {
            ColumnId = columnId;
        }

        public void AssignUser(Guid userId)
        {
            if (_assignments.Any(a => a.UserId == userId)) return;
            _assignments.Add(CardAssignment.Create(Id, userId));
        }

        public void UnassignUser(Guid userId)
        {
            var assignment = _assignments.FirstOrDefault(a => a.UserId == userId);
            if (assignment is not null) _assignments.Remove(assignment);
        }

        public Comment AddComment(Guid authorId, string authorName, string text)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(text);

            var comment = Comment.Create(Id, authorId, authorName, text);
            _comments.Add(comment);
            return comment;
        }

        public void RemoveComment(Guid commentId)
        {
            var comment = _comments.FirstOrDefault(c => c.Id == commentId);
            if (comment is not null) _comments.Remove(comment);
        }
    }
}