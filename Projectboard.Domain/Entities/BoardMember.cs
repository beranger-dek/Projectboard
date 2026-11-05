namespace Projectboard.Domain.Entities
{
    public class BoardMember
    {
        public Guid BoardId { get; private set; }
        public Guid UserId { get; private set; }
        public BoardRole Role { get; private set; }
        public DateTime JoinedAt { get; private set; }

        private BoardMember() { } // EF Core

        private BoardMember(Guid boardId, Guid userId, BoardRole role, DateTime joinedAt)
        {
            BoardId = boardId;
            UserId = userId;
            Role = role;
            JoinedAt = joinedAt;
        }

        public static BoardMember Create(Guid boardId, Guid userId, BoardRole role)
        {
            return new BoardMember(boardId, userId, role, DateTime.UtcNow);
        }
    }
}