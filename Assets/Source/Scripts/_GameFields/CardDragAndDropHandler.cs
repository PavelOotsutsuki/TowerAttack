using Cards;
using GameFields.Persons.Hands;
using GameFields.LightControls;
using CanvasSortOrders;
using Cards.Insides;
using Tools;

namespace GameFields
{
    public class CardDragAndDropHandler : TowerAttackDisposableClass, ICardDragAndDropHandler, ICardDragAndDropBlockable
    {
        private ICardDragAndDropHandHandler _cardDragAndDropHandPlayer; // readonly
        private IHandBlockable _handPlayerBlockable; // readonly
        private CardDragAndDropLightController _cardDragAndDropLightController; // readonly
        private CanvasSortOrder _sortOrder; // readonly

        public CardDragAndDropHandler(ICardDragAndDropHandHandler cardDragAndDropHandPlayer, IHandBlockable handPlayerBlockable,
            CardDragAndDropLightController cardDragAndDropLightController, SpeedUpButtonSortOrder sortOrder)
        {
            _cardDragAndDropHandPlayer = cardDragAndDropHandPlayer;
            _handPlayerBlockable = handPlayerBlockable;
            _cardDragAndDropLightController = cardDragAndDropLightController;
            _sortOrder = sortOrder;
        }

        protected override void OnDispose()
        {
            _cardDragAndDropHandPlayer = null;
            _handPlayerBlockable = null;
            _cardDragAndDropLightController = null;
            _sortOrder = null;

            base.OnDispose();
        }

        public float ReturnInSeatDuration { get { CheckThis(); return _cardDragAndDropHandPlayer.ReturnInSeatDuration; } }

        public bool IsDraggable(Card card)
        {
            CheckThis();

            return _cardDragAndDropHandPlayer.IsDraggable(card);
        }

        //public void OnCardAttack()
        //{
        //    _cardDragAndDropHandPlayer.OnCardAttack();
        //    _cardDragAndDropLightController.Deactivate();
        //    _sortOrder.SetDefaultIndex();
        //}

        public void OnCardDrag(Card card)
        {
            CheckThis();

            _cardDragAndDropHandPlayer.OnCardDrag(card);
            CardDragAndDropLightControllerActivateData lightActivateData = new CardDragAndDropLightControllerActivateData(card.CardCapability);
            _cardDragAndDropLightController.Activate(lightActivateData);
            _sortOrder.SetSortIndex(-1);
        }

        public void OnCardDrop()
        {
            CheckThis();

            _cardDragAndDropHandPlayer.OnCardDrop();
            _cardDragAndDropLightController.Deactivate();
            _sortOrder.SetDefaultIndex();
        }

        public void OnCardPlay()
        {
            CheckThis();

            _cardDragAndDropHandPlayer.OnCardPlay();
            _cardDragAndDropLightController.Deactivate();
            _sortOrder.SetDefaultIndex();
        }

        public void OnCardReturnInHand(Card card)
        {
            CheckThis();

            _cardDragAndDropHandPlayer.OnCardReturnInHand(card);
        }

        public void ForciblyBlock()
        {
            CheckThis();

            _handPlayerBlockable.ForciblyBlock();
            _cardDragAndDropLightController.Deactivate();
            _sortOrder.SetDefaultIndex();
        }

        public void Unblock()
        {
            CheckThis();

            _handPlayerBlockable.Unblock();
        }
    }
}