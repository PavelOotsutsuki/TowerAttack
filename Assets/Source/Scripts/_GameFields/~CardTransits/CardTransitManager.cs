using System;
using System.Threading;
using Cards;
using Cards.Views;
using Cysharp.Threading.Tasks;
using GameFields.CommonAnimations;
using GameFields.Decks;
using GameFields.DiscardPiles;
using GameFields.Histories;
using GameFields.Persons;
using GameFields.Persons.Fires;
using GameFields.Persons.Hands;
using GameFields.Persons.Towers;
using Tools;

namespace GameFields.CardTransits
{
    public class CardTransitManager : TowerAttackDisposableClass
    {
        private ITransitable _playerHand; // readonly
        private ITowerTransitable _playerTower; // readonly
        private ITransitable _enemyHand; // readonly
        private ITowerTransitable _enemyTower; // readonly
        private ITransitable _deck; // readonly
        private ITransitable _discardPile; // readonly
        private ICardTakable _fireRoot; // readonly
        private IFirePoolSeatable _playerFirePool; // readonly
        private IFirePoolSeatable _enemyFirePool; // readonly
        private CardLocationViewRoot _cardLocationViewRoot; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly
        private HistoryRoot _historyRoot; // readonly

        private IPlayerObject _playerObject; // readonly
        private IEnemyAIObject _enemyObject; // readonly

        public CardTransitManager(HandPlayer playerHand, HandAI enemyHand, Tower playerTower, Tower enemyTower, Deck deck,
            DiscardPile discardPile, FireRoot fireRoot, FirePool playerFirePool, FirePool enemyFirePool, CardLocationViewRoot cardLocationViewRoot,
            ViewTransitTypesRoot typesRoot, HistoryRoot historyRoot)
        {
            _playerHand = playerHand;
            _playerTower = playerTower;

            _enemyHand = enemyHand;
            _enemyTower = enemyTower;

            _deck = deck;
            _discardPile = discardPile;

            _fireRoot = fireRoot;

            _playerFirePool = playerFirePool;
            _enemyFirePool = enemyFirePool;

            _cardLocationViewRoot = cardLocationViewRoot;
            _typesRoot = typesRoot;

            _historyRoot = historyRoot;

            _playerObject = playerHand;
            _enemyObject = enemyHand;
        }

        protected override void OnDispose()
        {
            _playerHand = null;
            _playerTower = null;
            _enemyHand = null;
            _enemyTower = null;
            _deck = null;
            _discardPile = null;
            _fireRoot = null;
            _playerFirePool = null;
            _enemyFirePool = null;
            _cardLocationViewRoot = null;
            _typesRoot = null;
            _historyRoot = null;
            _playerObject = null;
            _enemyObject = null;

            base.OnDispose();
        }

        public void TransitCard(Card card, TransitFromType from, TransitToType to, Action callback = null, int index = -1)
        {
            CheckThis();

            TransitingCard(card, from, to, index, callback).Forget();
        }

        private async UniTask TransitingCard(Card card, TransitFromType from, TransitToType to, int index, Action callback)
        {
            CancellationToken token = card.CardToken; // Все действия происходят с картой, поэтому берем токен карты

            ICardTakable takable = from switch
            {
                TransitFromType.DiscardPile => _discardPile,
                TransitFromType.HandEnemy => _enemyHand,
                TransitFromType.HandPlayer => _playerHand,
                TransitFromType.FireRoot => _fireRoot,
                _ => throw new Exception($"Ошибка нахождения типа {typeof(TransitFromType)}: {from}")
            };

            ICardSeatable seatable = to switch
            {
                TransitToType.Deck => _deck,
                TransitToType.HandPlayer => _playerHand,
                TransitToType.HandEnemy => _enemyHand,
                TransitToType.DiscardPile => _discardPile,
                TransitToType.PlayerFirePool => null,
                TransitToType.EnemyFirePool => null,
                _ => throw new Exception($"Ошибка нахождения типа {typeof(TransitToType)}: {to}")
            };

            if (from == TransitFromType.FireRoot &&
                (to == TransitToType.PlayerFirePool || to == TransitToType.EnemyFirePool))
                throw new Exception("Ошибка: попытка положить карту из FirePool-а в FirePool. Зачем???");

            if (to == TransitToType.PlayerFirePool || to == TransitToType.EnemyFirePool)
            {
                if (index != -1)
                    throw new Exception("Задан индекс сжигания. Не задавай индекс!");

                CallbackHandler callbackHandler = new CallbackHandler();
                //OnFireLogicActivateData onFireLogicActivateData = new OnFireLogicActivateData(0.1f, callbackHandler, token);
                card.Fire(0.1f, callbackHandler);

                await UniTask.WaitUntil(() => callbackHandler.IsComplete, cancellationToken: token);

                IFirePoolSeatable fireSeatable = to switch
                {
                    TransitToType.PlayerFirePool => _playerFirePool,
                    TransitToType.EnemyFirePool => _enemyFirePool,
                    _ => throw new Exception($"Ошибка нахождения {typeof(IFirePoolSeatable)} типа {typeof(TransitToType)}: {to}")
                };

                if (index == -1)
                    index = _cardLocationViewRoot.IndexOf(_typesRoot.ConvertToViewType(from), card);

                if (takable.TryTakeAwayCard(card) == false)
                    throw new Exception("Ошибка: не найдена карта в from");

                ICardSeatable fireNewCardsSeatable = from switch
                {
                    TransitFromType.DiscardPile => _discardPile,
                    TransitFromType.HandEnemy => _enemyHand,
                    TransitFromType.HandPlayer => _playerHand,
                    _ => throw new Exception($"Ошибка нахождения типа {typeof(TransitFromType)}: {from}")
                };

                CallbackHandler callbackHandlerSeatInFirePool = new CallbackHandler();
                fireSeatable.SeatCard(card, fireNewCardsSeatable, index, callbackHandlerSeatInFirePool);

                await UniTask.WaitUntil(() => callbackHandlerSeatInFirePool.IsComplete, cancellationToken: token);

                callback?.Invoke();

                return;
            }

            if (takable.TryTakeAwayCard(card) == false)
                throw new Exception("Ошибка: не найдена карта в from");

            if (from == TransitFromType.FireRoot)
            {
                WaitUntilSeat(seatable, card, 1.3f, token, callback).Forget();
            }
            else
            {
                seatable.SeatCard(card, index);

                // Если была передача из руки в руку, значит карту украли
                if (from == TransitFromType.HandEnemy && to == TransitToType.HandPlayer)
                {
                    HistoryData historyData = new HistoryData(_playerObject, "Вербовка", new HistoryCardData(card));
                    _historyRoot.AddMsg(historyData);
                }
                else if (from == TransitFromType.HandPlayer && to == TransitToType.HandEnemy)
                {
                    card.SetVisibleForPlayerExtra();
                    HistoryData historyData = new HistoryData(_enemyObject, "Вербовка", new HistoryCardData(card));
                    _historyRoot.AddMsg(historyData);
                }
                callback?.Invoke();
            }
        }

        public bool TryExchangeTower(Card cardToTower, IPersonObject exchangeObject, TowerTransitType transitType)
        {
            CheckThis();

            ITowerTransitable exchangedTower = exchangeObject is IPlayerObject ? _playerTower : _enemyTower;
            ITransitable transitable = transitType switch
            {
                TowerTransitType.Deck => _deck,
                TowerTransitType.Hand => exchangeObject is IPlayerObject ? _playerHand : _enemyHand,
                _ => throw new NullReferenceException("TowerTransitType is not founded")
            };

            if (exchangedTower.TryTakeAwayCard(out Card towerCard) == false)
                return false;

            transitable.SeatCard(towerCard);

            if (transitable.TryTakeAwayCard(cardToTower) == false)
                return false;

            exchangedTower.SeatCard(cardToTower);

            return true;
        }

        private async UniTask WaitUntilSeat(ICardSeatable seatable, Card card, float duration, CancellationToken token, Action callback)
        {
            await UniTask.WaitForSeconds(duration, cancellationToken: token);

            InvertCardAnimationData invertCardAnimationData = new InvertCardAnimationData(0.5f, 0.5f, 0.5f, false, SideType.Front);
            using InvertCardAnimation invertCardAnimation = new InvertCardAnimation(invertCardAnimationData);
            invertCardAnimation.Play(card, token);

            await UniTask.WaitUntil(() => invertCardAnimation.IsComplete, cancellationToken: token);

            seatable.SeatCard(card);
            callback?.Invoke();
        }
    }
}