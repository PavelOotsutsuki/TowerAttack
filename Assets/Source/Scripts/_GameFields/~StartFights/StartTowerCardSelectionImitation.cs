using System;
using System.Collections.Generic;
using System.Threading;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Persons;
using GameFields.Persons.DrawCards;
using GameFields.Persons.Hands;
using GameFields.Persons.Towers;
using Random = UnityEngine.Random;

namespace GameFields.StartFights
{
    public class StartTowerCardSelectionImitation : StartTowerCardSelection, IEnemyAIObject
    {
        private readonly ICardTakable _hand; // readonly
        private readonly IDrawCardManager _drawCardManager; // readonly

        private readonly int _firstTurnCardsCount;
        private readonly StartTowerCardSelectionImitationData _data; // readonly

        private List<Card> _enemyCards;

        private bool _isDisposed = false;

        public StartTowerCardSelectionImitation(Person person, HandAI hand, TowerAI tower, int firstTurnCardsCount, StartTowerCardSelectionImitationData data) : base(tower)
        {
            _hand = hand;
            _drawCardManager = person;
            _data = data;

            _firstTurnCardsCount = firstTurnCardsCount;
        }

        // public override void Dispose()
        // {
        //     if (_isDisposed)
        //     {
        //         Debug.LogError($"Лишний Dispose() {GetType().Name}-а");
        //         return;
        //     }

        //     _isDisposed = true;
        //     Debug.Log($"Dispose: {GetType().Name}");

        //     base.Dispose();

        //     _hand = null;
        //     _drawCardManager = null;
        //     _data = null;
        //     _enemyCards = null;
        // }

        public override void StartProcess(CancellationToken token)
        {
            // if (_isDisposed)
            //     throw new Exception($"Объект {GetType().Name} is Disposed!");

            _enemyCards = _drawCardManager.DrawCards(_firstTurnCardsCount, token, () => StartEnemyProcess(token));
        }

        private void StartEnemyProcess(CancellationToken token)
        {
            StartingEnemyProcess(_enemyCards, token).Forget();
        }

        private async UniTask StartingEnemyProcess(IReadOnlyList<Card> enemyCards, CancellationToken token)
        {
            await UniTask.WaitForSeconds(_data.WaitDurationBeforeStartActions, cancellationToken: token);

            int selectedCardIndex = Random.Range(0, _firstTurnCardsCount);

            if (_hand.TryTakeAwayCard(enemyCards[selectedCardIndex]))
            {
                if (Tower.HasFreeSeat)
                {
                    Tower.SeatCard(enemyCards[selectedCardIndex]);
                }
                else
                {
                    throw new Exception("Не удалость посадить в замок");
                }
            }
            else
            {
                throw new Exception("Не удалось найти карту в руке");
            }
        }
    }
}