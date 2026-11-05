namespace Projectboard.Domain.Entities
{
    public class BoardInvite
    {
        public Guid Id { get; private set; }
        public Guid BoardId { get; private set; }
        public Guid InvitedUserId { get; private set; }
        public Guid InvitedByUserId { get; private set; }
        public InviteStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private BoardInvite() { } // EF Core

        private BoardInvite(Guid id, Guid boardId, Guid invitedUserId, Guid invitedByUserId, InviteStatus status, DateTime createdAt)
        {
            Id = id;
            BoardId = boardId;
            InvitedUserId = invitedUserId;
            InvitedByUserId = invitedByUserId;
            Status = status;
            CreatedAt = createdAt;
        }

        public static BoardInvite Create(Guid boardId, Guid invitedUserId, Guid invitedByUserId)
        {
            return new BoardInvite(Guid.NewGuid(), boardId, invitedUserId, invitedByUserId, InviteStatus.Pending, DateTime.UtcNow);
        }

        public void Accept()
        {
            if (Status != InviteStatus.Pending) throw new InvalidOperationException("This invite has already been responded to.");
            Status = InviteStatus.Accepted;
        }

        public void Decline()
        {
            if (Status != InviteStatus.Pending) throw new InvalidOperationException("This invite has already been responded to.");
            Status = InviteStatus.Declined;
        }
    }
}