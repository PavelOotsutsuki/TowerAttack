using System.Collections.Generic;
using Cards;
using Servers;

namespace GameFields.Persons.EffectHandlers.Slimes
{
    public class SlimeEffectHandler : EffectHandler, ITurnSkipper, ILengthyEffectHandler
    {
        private ISlimeEffectWorker _slimeEffectWorker; // readonly
        //private readonly List<Card> _turnCardsFromDeck;
        private IDrawnCardClearable _turnDrawnCards; // readonly

        private List<Card> _effectedCards; // readonly

        public SlimeEffectHandler(ISlimeEffectWorker slimeEffectWorker, IDrawnCardClearable turnDrawnCards,
            FightProcessDBManager fightProcessDBManager, bool isPlayersObject) : base(fightProcessDBManager, isPlayersObject)
        {
            _slimeEffectWorker = slimeEffectWorker;
            //_turnCardsFromDeck = new List<Card>();
            _turnDrawnCards = turnDrawnCards;
            _effectedCards = new List<Card>();
        }

        protected override void OnDispose()
        {
            _slimeEffectWorker = null;
            _turnDrawnCards = null;
            _effectedCards = null;

            base.OnDispose();
        }

        public bool CanSkip { get { CheckThis(); return _turnDrawnCards.IsVoid() && _effectedCards.Count > 0; } }
        //public IEnumerable<Card> TurnCardsFromDeck => _turnCardsFromDeck;

        public void Activate(Card card)
        {
            CheckThis();

            if (_effectedCards.Contains(card))
                return;

            _effectedCards.Add(card);
            _slimeEffectWorker.Activate();

            if (_effectedCards.Count == 1)
                FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, null, "ACTIVATE", GetType().Name);

            FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, card.LogID, "ADD", GetType().Name);
        }

        public void EndEffect(Card card)
        {
            CheckThis();

            if (_effectedCards.Contains(card) == false)
                return;

            _effectedCards.Remove(card);
            FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, card.LogID, "REMOVE", GetType().Name);

            if (_effectedCards.Count == 0)
            {
                _slimeEffectWorker.Deactivate();
                FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, null, "DEACTIVATE", GetType().Name);
            }
        }

        //void ITurnDrawCardWatcher.SetCard(Card card)
        //{
        //    _turnCardsFromDeck.Add(card);
        //}

        public void OnStartTurn()
        {
            CheckThis();
            //if (_countTurns > 0)
            //{
            //    _countTurns--;

            //    if (_countTurns == 0)
            //    {
            //        _slimeEffectWorker.Deactivate();
            //    }
            //}

            _turnDrawnCards.Clear();
        }
    }
}