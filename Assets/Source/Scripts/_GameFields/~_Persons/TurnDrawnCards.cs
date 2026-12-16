using System.Collections.Generic;
using Cards;
using GameFields.Persons;
using Tools;

namespace GameFields
{
    public class TurnDrawnCards : TowerAttackDisposableClass, IDrawnCardAdder, IDrawnCardWatcher, IDrawnCardClearable
    {
        private List<Card> _turnCards; // readonly

        public TurnDrawnCards()
        {
            _turnCards = new List<Card>();
        }

        protected override void OnDispose()
        {
            _turnCards = null;
            
            base.OnDispose();
        }

        public IEnumerable<Card> DrawnCards { get { CheckThis(); return _turnCards; } }

        public bool IsVoid()
        {
            CheckThis();

            return _turnCards.Count == 0;
        }

        public void Add(Card card)
        {
            CheckThis();

            _turnCards.Add(card);
        }

        public void Clear()
        {
            CheckThis();

            _turnCards.Clear();
        }
    }
}