using Tools;

namespace GameFields.Persons
{
    public class SkipTurnChecker : TowerAttackDisposableClass
    {
        private ITurnSkipper _slimeEffectHandler; // readonly
        private ITurnSkipper _hand; // readonly

        private bool _canSkip;

        public SkipTurnChecker(ITurnSkipper slimeEffectHandler, ITurnSkipper hand)
        {
            _slimeEffectHandler = slimeEffectHandler;
            _hand = hand;
        }

        protected override void OnDispose()
        {
            _slimeEffectHandler = null;
            _hand = null;
            
            base.OnDispose();
        }

        public bool CanSkip { get { CheckThis(); return _slimeEffectHandler.CanSkip || _canSkip; } }

        public void Activate()
        {
            CheckThis();

            _canSkip = false;

            if (_hand.CanSkip)
                _canSkip = true;
        }
    }
}