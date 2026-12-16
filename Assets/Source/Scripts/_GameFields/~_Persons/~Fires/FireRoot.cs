using System;
using System.Collections.Generic;
using System.Linq;
using Cards;
using GameFields.CardTransits;
using Tools;
using Tools.Utils;

namespace GameFields.Persons.Fires
{
    public class FireRoot : TowerAttackDisposableClass, ICardView, ICardTakable
    {
        private FirePool _playerFirePool; // readonly
        private FirePool _enemyFirePool; // readonly

        public FireRoot(FirePoolPlayer playerFirePool, FirePoolEnemy enemyFirePool)
        {
            _playerFirePool = playerFirePool;
            _enemyFirePool = enemyFirePool;
        }

        protected override void OnDispose()
        {
            _playerFirePool.Dispose();
            _enemyFirePool.Dispose();

            _playerFirePool = null;
            _enemyFirePool = null;

            base.OnDispose();
        }

        public int Count { get { CheckThis(); return _playerFirePool.Count + _enemyFirePool.Count; } }
        public IEnumerable<Card> AllCards
        {
            get
            {
                CheckThis();

                List<Card> allCards = new List<Card>();

                allCards.AddRange(_playerFirePool.FireList);
                allCards.AddRange(_enemyFirePool.FireList);

                return allCards;
            }
        }

        //public void Clear()
        //{
        //    _playerFirePool.Clear();
        //    _enemyFirePool.Clear();
        //}

        public bool TryTakeAwayCard(Card card)
        {
            CheckThis();

            if (AllCards.Contains(card) == false)
                return false;

            if (_playerFirePool.FireList.Contains(card))
                _playerFirePool.Remove(card);

            if (_enemyFirePool.FireList.Contains(card))
                _enemyFirePool.Remove(card);

            return true;
        }

        public bool IsHasCards(int count, IEnumerable<int> exceptions = null)
        {
            CheckThis();

            exceptions ??= new List<int>();

            int thisCount = AllCards.Where(c => exceptions.Contains(c.ViewData.Number) == false).Count();

            return thisCount >= count;
        }

        public int IndexOf(Card card)
        {
            CheckThis();

            if (_playerFirePool.FireList.Contains(card))
                return _playerFirePool.IndexOf(card);

            return _enemyFirePool.IndexOf(card);
        }

        public bool Contains(int number)
        {
            CheckThis();

            return AllCards.Select(c => c.ViewData.Number).Contains(number);
        }

        public IReadOnlyList<Card> ViewRandomCards(int count, IEnumerable<int> exceptions)
        {
            CheckThis();

            List<int> existingIndices = new List<int>();
            List<Card> result = new List<Card>();

            IReadOnlyList<Card> cards = Utils.Shuffle(AllCards);

            for (int c = 0; c < count; c++)
            {
                for (int i = 0; i < cards.Count; i++)
                {
                    if (existingIndices.Contains(cards[i].ViewData.Number) == false && exceptions.Contains(cards[i].ViewData.Number) == false)
                    {
                        result.Add(cards[i]);
                        existingIndices.Add(cards[i].ViewData.Number);
                    }
                }
            }

            if (result.Count < count)
            {
                for (int c = result.Count - 1; c < count; c++)
                {
                    for (int i = 0; i < cards.Count; i++)
                    {
                        if (exceptions.Contains(cards[i].ViewData.Number) == false)
                        {
                            result.Add(cards[i]);
                            existingIndices.Add(cards[i].ViewData.Number);
                        }
                    }
                }
            }

            if (result.Count < count)
            {
                for (int c = result.Count - 1; c < count; c++)
                {
                    for (int i = 0; i < cards.Count; i++)
                    {
                        result.Add(cards[i]);
                        existingIndices.Add(cards[i].ViewData.Number);
                    }
                }
            }

            if (result.Count < count)
                throw new Exception("Ошибка вычисления чисел. Слишком мало карт!");

            return result;
        }
    }
}