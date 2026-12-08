using Cards.Animations;
using Cards.Views;
using Tools;

namespace Cards.Insides
{
    internal class CardSideFlipper : TowerAttackDisposableClass
    {
        private CardFront _front; // readonly
        private CardBack _back; // readonly
        private CardDragAndDrop _cardDragAndDrop; // readonly
        private CardFrame _cardFrame; // readonly
        private CardSpriteManager _cardSpriteManager; // readonly

        private SideType _currentSide;

        public CardSideFlipper(CardFront front, CardBack back, CardDragAndDrop cardDragAndDrop, CardFrame cardFrame,
            CardSpriteManager cardSpriteManager)
        {
            _front = front;
            _back = back;
            _cardDragAndDrop = cardDragAndDrop;
            _cardFrame = cardFrame;
            _cardSpriteManager = cardSpriteManager;
        }

        protected override void OnDispose()
        {
            _front = null;
            _back = null;
            _cardDragAndDrop = null;
            _cardFrame = null;
            _cardSpriteManager = null;

            base.OnDispose();
        }

        public SideType CurrentSide { get { CheckThis(); return _currentSide; } }

        public void SetSide(SideType side)
        {
            CheckThis();

            _front.gameObject.SetActive(side == SideType.Front);
            _back.gameObject.SetActive(side == SideType.Back);

            _currentSide = side;

            if (_currentSide == SideType.Back)
            {
                _cardFrame.Neutral();
            }

            if (side == SideType.Front)
            {
                _cardSpriteManager.Activate();
            }
            else
            {
                _cardSpriteManager.Deactivate();
            }
        }

        public void ActivateInteraction()
        {
            CheckThis();

            _cardDragAndDrop.enabled = true;
            _front.Unblock();
        }

        public void DeactivateInteraction()
        {
            CheckThis();

            _cardDragAndDrop.enabled = false;
            _front.Block();
        }
    }
}