

namespace Projectboard.Domain.Entities
{
    public class Board
    {
        private readonly List<Column> _columns = new();
        private readonly List<ActivityEntry> _activity = new();

        public Guid Id { get; private set; }
        public string Name { get; private set; } = "New Column";
        public Guid OwnerId { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public IReadOnlyCollection<Column> Columns => _columns.AsReadOnly();
        public IReadOnlyCollection<ActivityEntry> Activity => _activity.AsReadOnly();

        private Board() { } // EF Core

        private Board(Guid id, string name, Guid ownerId, DateTime createdAt)
        {
            Id = id;
            Name = name;
            OwnerId = ownerId;
            CreatedAt = createdAt;
        }

        public static Board Create(string name, Guid ownerId)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);

            var board = new Board(Guid.NewGuid(), name, ownerId, DateTime.UtcNow);

            // Seed with the standard three columns, matching the frontend's default layout
            board._columns.Add(Column.Create(board.Id, "To Do", order: 0, isFixed: false));
            board._columns.Add(Column.Create(board.Id, "In Progress", order: 1, isFixed: false));
            board._columns.Add(Column.Create(board.Id, "Done", order: 2, isFixed: true));

            return board;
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

        public void LogActivity(string message, Guid authorId, string authorName, string v)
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