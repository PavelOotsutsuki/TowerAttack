using Cards;
using Tools;
using UnityEngine;
using Tools.Utils.Movements;
using GameFields.Persons.Hands;
using GameFields.Persons.DrawCards;
using Cards.DependencyInterlayers;
using GameFields.CardTransits;
using GameFields.Histories;
using Cysharp.Threading.Tasks;
using System.Threading;
using Servers;
using Tools.Settings;

namespace GameFields.Persons.EnemyProcessImitations
{
    public class CardDragAndDropImitationActions : TowerAttackDisposableClass, IEnemyAIObject
    {
        private ICardDragAndDropHandHandler _hand; // readonly
        private ICardDropPlace _cardDropPlaceImitation; // readonly
        private IAttackable _attackZone; // readonly

        private ICardSeatable _discardPile; // readonly
        private IDrawCardManager _drawCardManager; // readonly
        private ICardSeatable _handPlayer; // readonly

        private HistoryRoot _historyRoot; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly

        private Card _activeCard;
        private ReadOnlyRectTransform _readOnlyCardTransform;
        private Movement _cardMovement;

        private bool _isMoving;

        private bool _isForging;

        public CardDragAndDropImitationActions(ICardDragAndDropHandHandler hand, ICardDropPlace cardDropPlaceImitation, IAttackable attackZone,
            ICardSeatable discardPile, IDrawCardManager drawCardManager, ICardSeatable handPlayer, HistoryRoot historyRoot,
            FightProcessDBManager fightProcessDBManager)
        {
            _hand = hand;
            _cardDropPlaceImitation = cardDropPlaceImitation;
            _attackZone = attackZone;

            _discardPile = discardPile;
            _drawCardManager = drawCardManager;
            _handPlayer = handPlayer;

            _historyRoot = historyRoot;
            _fightProcessDBManager = fightProcessDBManager;

            _isMoving = false;
        }

        protected override void OnDispose()
        {
            _hand = null;
            _cardDropPlaceImitation = null;
            _attackZone = null;
            _discardPile = null;
            _drawCardManager = null;
            _handPlayer = null;
            _historyRoot = null;
            _fightProcessDBManager = null;
            _activeCard = null;
            _readOnlyCardTransform = null;
            _cardMovement = null;

            base.OnDispose();
        }

        internal void SetCard(Card card)
        {
            CheckThis();

            _activeCard = card;
            _readOnlyCardTransform = _activeCard.RORTransform;
            _cardMovement = _activeCard.CardMovement;
        }

        public void ViewCard(float duration, float yDirection)
        {
            CheckThis();

            Vector3 position = _readOnlyCardTransform.GetLocalPosition();
            position.y += _readOnlyCardTransform.GetHeight() / 2 * yDirection;

            _cardMovement.MoveLocalSmoothly(position, Vector3.zero, duration, _activeCard.DefaultScaleVector);
        }

        public void MoveOnPlace(float duration)
        {
            CheckThis();

            _isMoving = true;

            MoveOnPlace(_cardDropPlaceImitation.RORTransform.GetPosition(), duration);

            _hand.OnCardDrag(_activeCard);
        }

        public bool CanPlay()
        {
            CheckThis();

            return _cardDropPlaceImitation.HasFreeSeat;
        }

        public async UniTask Play(CancellationToken token)
        {
            CheckThis();

            await UniTask.WaitUntil(() => _isMoving == false, cancellationToken: token);

            _hand.OnCardPlay();
            _activeCard.Play();
            // _cardDropPlaceImitation.SeatCard(_activeCard);
        }

        public void HandTransfer()
        {
            CheckThis();

            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, false, _activeCard.LogID, GameSettings.HandTransfer_DBLog, null);
            _hand.OnCardDrag(_activeCard);
            _hand.OnCardPlay();

            _handPlayer.SeatCard(_activeCard);

            HistoryCardData historyCardData = new HistoryCardData(_activeCard);
            HistoryData historyData = new HistoryData(this, "Передача: ", historyCardData);
            _historyRoot.AddMsg(historyData);
        }

        public async UniTask Forging(CancellationToken token)
        {
            CheckThis();

            _isForging = false;
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, false, _activeCard.LogID, "FORGING", null);

            _hand.OnCardDrag(_activeCard);
            _hand.OnCardPlay();

            _discardPile.SeatCard(_activeCard);
            _drawCardManager.DrawCards(1, token, ForgingContinue);

            HistoryCardData historyCardData = new HistoryCardData(_activeCard);
            HistoryData historyData = new HistoryData(this, "Гномичья ковка: ", historyCardData);
            _historyRoot.AddMsg(historyData);

            await UniTask.WaitUntil(() => _isForging, cancellationToken: token);
        }

        private void ForgingContinue()
        {
            _isForging = true;
        }

        public void Attack()
        {
            _hand.OnCardDrag(_activeCard);
            _hand.OnCardPlay();
            //_hand.OnCardAttack();
            _attackZone.Attack(_activeCard);
        }

        //public void ReturnInHand(float returnToHandDuration)
        //{
        //    ReturningInHand(returnToHandDuration).ToUniTask();
        //}

        public async UniTask ReturningInHand(float returnToHandDuration, CancellationToken token)
        {
            await UniTask.WaitUntil(() => _isMoving == false, cancellationToken: token);

            _hand.OnCardDrop();
            _cardMovement.MoveLocalSmoothly(Vector2.zero, Vector3.zero, returnToHandDuration, _activeCard.DefaultScaleVector);
        }

        private void MoveOnPlace(Vector3 position, float duration)
        {
            Vector3 rotation = _readOnlyCardTransform.GetRotationVector();
            Vector3 downWay = position;

            _cardMovement.MoveLinear(downWay, rotation, duration, () => _isMoving = false);
        }

        ////
        ///
        //public void MoveOnAttackPlace(float duration)
        //{
        //    _isMoving = true;

        //    MoveOnPlace(_cardDropPlaceImitation.ReadOnlyRectTransform.GetPosition(), duration);

        //    _hand.OnCardDrag(_activeCard);
        //}
    }
}