using System;
using Cards.Animations.Curses;
using Tools;
using UnityEngine;

namespace Cards.Animations
{
    [Serializable]
    internal class CardSpriteManager : TowerAttackSerializableDisposableClass, IWorkable
    {
        [SerializeField] private CardCurseAnimation _cardCurseAnimation;

        private CardSpriteModeManager _cardSpriteModeManager;

        public bool? IsActive { get; private set; } = null;

        public void Init(CardSpriteModeManager cardSpriteModeManager, CurseAnimator curseAnimator)
        {
            StartInit();

            _cardSpriteModeManager = cardSpriteModeManager;

            _cardCurseAnimation.Init(curseAnimator);
        }

        protected override void OnDispose()
        {
            _cardCurseAnimation.Dispose();

            _cardCurseAnimation = null;
            _cardSpriteModeManager = null;

            base.OnDispose();
        }

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            if (_cardSpriteModeManager.IsCursed)
                _cardCurseAnimation.Activate();
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            _cardCurseAnimation.Deactivate();
        }

        public void Reset()
        {
            CheckThis();

            _cardCurseAnimation.Reset();
        }
    }
}