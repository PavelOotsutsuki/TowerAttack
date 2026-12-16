using System.Collections.Generic;
using System;
using Tools;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Decks;
using System.Threading;

namespace GameFields.Persons.DrawCards
{
    public class DrawCardRoot : TowerAttackDisposableClass, IDrawCardManager
    {
        private IDrawCardAnimationWatcher _drawCardAnimationWatcher; // readonly
        private IDeckTake _deck; // readonly

        private IDrawCardAnimation _currentDrawCardAnimation;

        public DrawCardRoot(IDrawCardAnimationWatcher drawCardAnimationWatcher, IDeckTake deck)
        {
            _drawCardAnimationWatcher = drawCardAnimationWatcher;
            _deck = deck;
        }

        protected override void OnDispose()
        {
            _drawCardAnimationWatcher = null;
            _deck = null;
            _currentDrawCardAnimation = null;

            base.OnDispose();
        }

        public bool IsDrawing { get; private set; } = false;

        public List<Card> DrawCards(int countCards, CancellationToken token, Action callback = null)
        {
            CheckThis();

            _currentDrawCardAnimation = _drawCardAnimationWatcher.CurrentAnimation;
            return TakeCards(countCards, token, callback);
        }

        //public void DrawCards(IDrawCardAnimation drawCardAnimation, int countCards, Action callback = null)
        //{
        //    _currentDrawCardAnimation = drawCardAnimation;
        //    TakeCards(countCards, callback);
        //}

        public int DrawCard(Card card, CancellationToken token, Action callback = null, int indexAdd = -1)
        {
            CheckThis();

            int indexDeck = _deck.IndexOf(card);

            if (_deck.TryTakeAwayCard(card) == false)
            {
                throw new Exception("Пытаемся взять карты которой нет");
            }

            _currentDrawCardAnimation = _drawCardAnimationWatcher.CurrentAnimation;

            DrawingCards(new List<Card>() { card }, callback, token, indexAdd).Forget();

            return indexDeck;
        }

        private List<Card> TakeCards(int countCards, CancellationToken token, Action callback = null)
        {
            List<Card> drawnCards = new List<Card>();
            List<Card> drawnEffectCards = new List<Card>();

            for (int i = 0; i < countCards; i++)
            {
                if (_deck.IsHasCards(1))
                {
                    Card card = _deck.TakeTopCard();

                    if (_currentDrawCardAnimation is not FireDrawCardAnimation)
                        drawnCards.Add(card);

                    drawnEffectCards.Add(card);
                }
            }

            DrawingCards(drawnEffectCards, callback, token).Forget();

            return drawnCards;
        }

        private async UniTask DrawingCards(IReadOnlyList<Card> cards, Action callback, CancellationToken token, int indexAdd = -1)
        {
            IsDrawing = true;

            IDrawCardAnimation currentDrawCardAnimation = _currentDrawCardAnimation;

            //if (cards.Count > 0)
            //{
            //    for (int i = 0; i < cards.Count; i++)
            //    {
            //        Card card = cards[i];
            //        currentDrawCardAnimation.Play(card);

            //        yield return new WaitUntil(() => currentDrawCardAnimation.IsComplete);
            //    }
            //}
            currentDrawCardAnimation.Play(cards, indexAdd, token);
            await UniTask.WaitUntil(() => currentDrawCardAnimation.IsComplete, cancellationToken: token);

            callback?.Invoke();
            IsDrawing = false;
        }
    }
}