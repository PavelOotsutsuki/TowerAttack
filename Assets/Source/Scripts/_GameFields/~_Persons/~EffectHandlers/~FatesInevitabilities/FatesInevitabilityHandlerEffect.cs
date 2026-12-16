using Cards;
using Tools;

namespace GameFields.Persons.EffectHandlers.FatesInevitabilities
{
    public class FatesInevitabilityHandlerEffect : TowerAttackDisposableClass
    {
        private readonly int _startTurns;
        private Card _card; // readonly

        private int _restTurns;

        public FatesInevitabilityHandlerEffect(Card card, int countTurns)
        {
            _startTurns = countTurns;
            _card = card;
            _restTurns = _startTurns;
        }

        protected override void OnDispose()
        {
            _card = null;

            base.OnDispose();
        }

        public Card Card { get { CheckThis(); return _card; } }

        public bool CanActivate() // Если ход первый, то способность не активируем
        {
            CheckThis();

            return _startTurns == _restTurns == false;
        }

        public void Next()
        {
            CheckThis();

            _restTurns--;
        }

        public bool IsReadyToDestroy()
        {
            CheckThis();

            return _restTurns <= 0;
        }
    }
}