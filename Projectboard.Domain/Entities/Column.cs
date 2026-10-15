using System;
using System.Collections.Generic;
using System.Text;

namespace Projectboard.Domain.Entities
{
    public class Column
    {
        private readonly List<Card> _cards = new();

        public Guid Id { get; private set; }
        public Guid BoardId { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public int Order { get; private set; }
        public bool IsFixed { get; private set; } // true only for the Done column — can't be renamed or deleted

        public IReadOnlyCollection<Card> Cards => _cards.AsReadOnly();

        private Column() { } // EF Core

        private Column(Guid id, Guid boardId, string title, int order, bool isFixed)
        {
            Id = id;
            BoardId = boardId;
            Title = title;
            Order = order;
            IsFixed = isFixed;
        }

        public static Column Create(Guid boardId, string title, int order, bool isFixed)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            return new Column(Guid.NewGuid(), boardId, title, order, isFixed);
        }

        public void Rename(string title)
        {
            if (IsFixed) throw new InvalidOperationException("The fixed Done column cannot be renamed.");

            ArgumentException.ThrowIfNullOrWhiteSpace(title);
            Title = title;
        }

        public Card AddCard(string title)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            var nextOrder = _cards.Count;
            var card = Card.Create(Id, title, nextOrder);
            _cards.Add(card);
            return card;
        }

        public void RemoveCard(Guid cardId)
        {
            var card = _cards.FirstOrDefault(c => c.Id == cardId);
            if (card is not null) _cards.Remove(card);
        }

        // Moves (or reorders) a card into this column at a specific position.
        // Used for both cross-column moves and same-column reordering.
        public void InsertCard(Card card, int atIndex)
        {
            card.MoveToColumn(Id);
            var index = Math.Clamp(atIndex, 0, _cards.Count);
            _cards.Insert(index, card);
            ReindexCards();
        }

        public void TakeCardOut(Card card)
        {
            _cards.Remove(card);
            ReindexCards();
        }

        private void ReindexCards()
        {
            for (int i = 0; i < _cards.Count; i++)
            {
                _cards[i].SetOrder(i);
            }
        }
    }
}