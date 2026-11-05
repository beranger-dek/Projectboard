

namespace Projectboard.Domain.Entities
{
    public class Board
    {
        private readonly List<Column> _columns = new();
        private readonly List<ActivityEntry> _activity = new();
        private readonly List<BoardMember> _members = new();

        public Guid Id { get; private set; }
        public string Name { get; private set; } = "New Column";
        public Guid OwnerId { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public IReadOnlyCollection<Column> Columns => _columns.AsReadOnly();
        public IReadOnlyCollection<ActivityEntry> Activity => _activity.AsReadOnly();
        public IReadOnlyCollection<BoardMember> Members => _members.AsReadOnly();

        private Board() { } // EF Core

        private Board(Guid id, string name, Guid ownerId, DateTime createdAt)
        {
            Id = id;
            Name = name;
            OwnerId = ownerId;
            CreatedAt = createdAt;
        }

        public static Board Create(
            string name,
            Guid ownerId,
            string todoTitle = "To Do",
            string inProgressTitle = "In Progress",
            string doneTitle = "Done")
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            var board = new Board(Guid.NewGuid(), name, ownerId, DateTime.UtcNow);

            board._columns.Add(Column.Create(board.Id, todoTitle, order: 0, isFixed: false));
            board._columns.Add(Column.Create(board.Id, inProgressTitle, order: 1, isFixed: false));
            board._columns.Add(Column.Create(board.Id, doneTitle, order: 2, isFixed: true));

            board._members.Add(BoardMember.Create(board.Id, ownerId, BoardRole.Owner));

            return board;
        }

        public bool HasAccess(Guid userId) => _members.Any(m => m.UserId == userId);

        public bool IsOwner(Guid userId) => _members.Any(m => m.UserId == userId && m.Role == BoardRole.Owner);

        public void AddMember(Guid userId, BoardRole role)
        {
            if (_members.Any(m => m.UserId == userId)) return; // already a member, no-op
            _members.Add(BoardMember.Create(Id, userId, role));
        }

        public void RemoveMember(Guid userId)
        {
            var member = _members.FirstOrDefault(m => m.UserId == userId);
            if (member is null) return;
            if (member.Role == BoardRole.Owner) throw new InvalidOperationException("Cannot remove the board's owner.");
            _members.Remove(member);
        }

        public void Rename(string name)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name;
        }

        public Column AddColumn(string title)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            var nonFixedCount = _columns.Count(c => !c.IsFixed);
            var nextOrder = _columns.Count; // new column always goes at the end of the ordering for now

            var column = Column.Create(Id, title, nextOrder, isFixed: false);
            _columns.Add(column);
            return column;
        }

        public void RemoveColumn(Guid columnId)
        {
            var column = _columns.FirstOrDefault(c => c.Id == columnId);
            if (column is null) return;
            if (column.IsFixed) throw new InvalidOperationException("The fixed Done column cannot be removed.");

            _columns.Remove(column);
        }
        public void RenameColumn(Guid columnId, string title)
        {
            var column = _columns.FirstOrDefault(c => c.Id == columnId)
                ?? throw new InvalidOperationException("Column does not belong to this board.");

            column.Rename(title);
        }

        public void LogActivity(string message, Guid authorId, string authorName)
        {
            _activity.Insert(0, ActivityEntry.Create(Id, message, authorId, authorName));

            const int maxEntries = 50;
            if (_activity.Count > maxEntries)
            {
                _activity.RemoveRange(maxEntries, _activity.Count - maxEntries);
            }
        }
    }
}