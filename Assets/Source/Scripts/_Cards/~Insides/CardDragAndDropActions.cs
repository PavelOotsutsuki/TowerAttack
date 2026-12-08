using Cards.DependencyInterlayers;
using Cards.Views;
using UnityEngine;
using Tools;

namespace Cards.Insides
{
    internal class CardDragAndDropActions : TowerAttackDisposableClass
    {
        private CardFront _cardFront; // readonly
        private Card _card; // readonly
        private ICardDragAndDropHandler _cardDragAndDropHandler; // readonly

        internal CardDragAndDropActions(CardFront cardFront, Card card, ICardDragAndDropHandler cardDragAndDropHandler)
        {
            _cardFront = cardFront;
            _card = card;
            _cardDragAndDropHandler = cardDragAndDropHandler;
        }

        protected override void OnDispose()
        {
            _cardFront = null;
            _card = null;
            _cardDragAndDropHandler = null;

            base.OnDispose();
        }

        internal float ReturnInHandDuration { get { CheckThis(); return _cardDragAndDropHandler.ReturnInSeatDuration; } }
        internal bool CanDrag()
        {
            CheckThis();

            return _cardDragAndDropHandler.IsDraggable(_card) && _cardFront.IsBlock == false;
        }

        internal void StartDrag()
        {
            CheckThis();

            if (_cardFront.IsBlock == false)
            {
                _cardFront.EndReview();
            }
            else
            {
                Debug.Log("StartDrag when _cardFront.IsBlock");
            }

            _cardDragAndDropHandler.OnCardDrag(_card);

            _cardFront.Block();
        }

        internal void OnReturnInHand(bool isPointerOnCard)
        {
            CheckThis();

            _cardDragAndDropHandler.OnCardReturnInHand(_card);

            if (isPointerOnCard && _cardFront.IsBlock == false)
            {
                _cardFront.StartReview();
            }
        }

        internal bool CanDrop(ITableDrop tableDrop)
        {
            CheckThis();

            return tableDrop.HasFreeSeat && tableDrop.CanPlay;
        }

        internal void StartEndDrag()
        {
            CheckThis();

            _cardDragAndDropHandler.OnCardDrop();
        }

        internal void PlayCard()
        {
            CheckThis();

            _cardDragAndDropHandler.OnCardPlay();
            _card.Play();
        }

        internal void Attack(IAttackable cardAttackZone)
        {
            CheckThis();

            cardAttackZone.Attack(_card);
            _cardDragAndDropHandler.OnCardPlay();
        }

        internal bool IsForgable()
        {
            CheckThis();

            return (_card.CardCapability & CardCapability.GnomeForging) == CardCapability.GnomeForging;
        }

        internal bool IsAttackable()
        {
            CheckThis();

            return (_card.CardCapability & CardCapability.Attack) == CardCapability.Attack;
        }

        internal bool IsPlayable()
        {
            CheckThis();

            return (_card.CardCapability & CardCapability.Play) == CardCapability.Play;
        }

        internal bool IsHandTransferable()
        {
            CheckThis();

            return (_card.CardCapability & CardCapability.HandTransfer) == CardCapability.HandTransfer;
        }

        internal void StartForging(IForging forgingZone)
        {
            CheckThis();

            forgingZone.StartExtraEffect(_card);
            _cardDragAndDropHandler.OnCardPlay();
        }

        internal void StartHandTransfing(IHandTransferable handTransferZone)
        {
            CheckThis();

            handTransferZone.StartExtraEffect(_card);
            _cardDragAndDropHandler.OnCardPlay();
        }

        internal void ReturnInHand(float duration)
        {
            CheckThis();

            _card.CardMovement.MoveLocalSmoothly(Vector2.zero, Quaternion.identity.eulerAngles, duration, _card.DefaultScaleVector);
        }
    }
}