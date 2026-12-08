using System;
using System.Collections.Generic;
using System.Linq;
using Cards;
using GameFields.Decks;
using GameFields.DiscardPiles;
using GameFields.Persons.Fires;
using GameFields.Persons.Hands;
using GameFields.Persons.Tables;
using Tools;
using Tools.Utils;

namespace GameFields.CardTransits
{
    public class CardLocationViewRoot : TowerAttackDisposableClass
    {
        private ICardWatcher _allCardsWatcher; // readonly
        private IDeckView _deckView; // readonly

        private Dictionary<ViewType, ICardView> _views; // readonly

        public CardLocationViewRoot(ICardWatcher allCardsWatcher, IDeckView deckView, HandPlayer handPlayer, HandAI handAI,
            DiscardPile discardPile, FireRoot fireRoot, Table tablePlayer, Table tableAI)
        {
            _allCardsWatcher = allCardsWatcher;
            _deckView = deckView;

            _views = new Dictionary<ViewType, ICardView>()
            {
                { ViewType.Deck, deckView },
                { ViewType.DiscardPile, discardPile },
                { ViewType.FireRoot, fireRoot },
                { ViewType.HandAI, handAI },
                { ViewType.HandPlayer, handPlayer },
                { ViewType.TableAI, tableAI },
                { ViewType.TablePlayer, tablePlayer }
            };
        }

        protected override void OnDispose()
        {
            _allCardsWatcher = null;
            _deckView = null;
            _views = null;

            base.OnDispose();
        }

        public IEnumerable<Card> GetAllCards(ViewType viewType)
        {
            CheckThis();

            return _views[viewType].AllCards;
        }

        public Card ViewRandomCardFromAllCards(IEnumerable<int> exceptions, IEnumerable<ViewType> noContains = null)
        {
            CheckThis();

            IReadOnlyList<Card> cards = _allCardsWatcher.Cards;

            Func<int, bool> viewTypesContains = (int number) =>
            {
                if (noContains == null)
                    return false;

                foreach (ViewType viewType in noContains)
                {
                    ICardView target = _views[viewType];

                    if (target.Contains(number))
                        return true;
                }

                return false;
            };

            cards = Utils.Shuffle(cards);

            for (int i = 0; i < cards.Count; i++)
            {
                if (exceptions.Contains(cards[i].ViewData.Number) == false && viewTypesContains.Invoke(cards[i].ViewData.Number) == false)
                {
                    return cards[i];
                }
            }

            for (int i = 0; i < cards.Count; i++)
            {
                if (exceptions.Contains(cards[i].ViewData.Number) == false)
                {
                    return cards[i];
                }
            }

            return cards[0];
        }

        public int IndexOf(ViewType viewType, Card card)
        {
            CheckThis();

            ICardView cardView = _views[viewType];

            return cardView.IndexOf(card);
        }

        public bool TryViewDeckLastCards(out IReadOnlyList<Card> cards, int countCards)
        {
            CheckThis();

            cards = null;

            if (_deckView.IsHasCards(1) == false)
                return false;

            List<Card> currentCards = new List<Card>();

            for (int i = 0; i < countCards; i++)
            {
                if (_deckView.IsHasCards(i + 1))
                    currentCards.Add(_deckView.ViewCardFromEndDeck(i));
            }

            cards = currentCards;
            return true;
        }

        public bool TryViewDeckTopCards(out IReadOnlyList<Card> cards, int countCards)
        {
            CheckThis();

            cards = null;

            if (_deckView.IsHasCards(countCards) == false)
                return false;

            List<Card> currentCards = new List<Card>();

            for (int i = 0; i < countCards; i++)
            {
                currentCards.Add(_deckView.ViewCardFromTopDeck(i));
            }

            cards = currentCards;
            return true;
        }

        // Пытается найти определенное кол-во карт. Если не находит, находит сколько есть. Если ничего нет - false
        public bool TryView(out IReadOnlyList<Card> cards, int countCards, ViewType viewType, IEnumerable<int> exceptions = null)
        {
            CheckThis();

            exceptions ??= new List<int>();

            ICardView target = _views[viewType];

            cards = null;
            int realCountCards;

            for (realCountCards = countCards; realCountCards > 0; realCountCards--)
            {
                if (target.IsHasCards(realCountCards, exceptions))
                    break;
            }

            if (realCountCards == 0)
                return false;

            cards = target.ViewRandomCards(realCountCards, exceptions);
            return true;
        }
    }
}