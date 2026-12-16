using System.Collections.Generic;
using System.Linq;
using Cards;
using Cards.Effects;
using GameFields.CardTransits;
using GameFields.Decks;
using GameFields.Persons.EffectHandlers;
using GameFields.Persons.Hands;
using Tools;

namespace GameFields
{
    public class FightDrawResultManager : TowerAttackDisposableClass
    {
        private ICardView _handAI;
        private ICardView _handPlayer;
        private ICardView _deck;
        private PersonEffectsHandlerRoot _personEffectsHandlerRoot;

        public FightDrawResultManager(HandAI handAI, HandPlayer handPlayer, Deck deck, PersonEffectsHandlerRoot personEffectsHandlerRoot)
        {
            _handAI = handAI;
            _handPlayer = handPlayer;
            _deck = deck;
            _personEffectsHandlerRoot = personEffectsHandlerRoot;
        }

        protected override void OnDispose()
        {
            _handAI = null;
            _handPlayer = null;
            _deck = null;
            _personEffectsHandlerRoot = null;

            base.OnDispose();
        }

        public bool IsDrawResult
        {
            get
            {
                CheckThis();
                // Ищем все карты которые можем разыграть 
                IEnumerable<Card> handAICards = _handAI.AllCards.Where(c => c.EffectType != EffectType.CursedMark);
                IEnumerable<Card> handPlayerCards = _handPlayer.AllCards.Where(c => c.EffectType != EffectType.CursedMark);
                IEnumerable<Card> deckCards = _deck.AllCards;

                bool hasCards;

                if ((handAICards.Count() + handPlayerCards.Count() + deckCards.Count()) == 0)
                {
                    hasCards = false;
                }
                else
                {
                    hasCards = true;
                }

                return hasCards == false && _personEffectsHandlerRoot.IsActiveLengthyEffectCapableWinAlone() == false;
            }
        }
    }
}