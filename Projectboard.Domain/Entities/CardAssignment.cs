using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Domain.Entities
{
    // Join entity for the many-to-many Card <-> User assignment relationship.
    public class CardAssignment
    {
        public Guid CardId { get; private set; }
        public Guid UserId { get; private set; }

        private CardAssignment() { } // EF Core

        private CardAssignment(Guid cardId, Guid userId)
        {
            CardId = cardId;
            UserId = userId;
        }

        public static CardAssignment Create(Guid cardId, Guid userId)
        {
            return new CardAssignment(cardId, userId);
        }
    }
}