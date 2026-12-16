using Cards;
using Tools;

namespace GameFields.Persons.EffectHandlers
{
    public class PersonEffectsHandlerRoot : TowerAttackDisposableClass
    {
        private PersonEffectsHandler _enemyEffectsHandler; // readonly
        private PersonEffectsHandler _playerEffectsHandler; // readonly

        public PersonEffectsHandlerRoot(PersonEffectsHandler enemyEffectsHandler, PersonEffectsHandler playerEffectsHandler)
        {
            _enemyEffectsHandler = enemyEffectsHandler;
            _playerEffectsHandler = playerEffectsHandler;
        }

        protected override void OnDispose()
        {
            _enemyEffectsHandler.Dispose();
            _playerEffectsHandler.Dispose();

            _enemyEffectsHandler = null;
            _playerEffectsHandler = null;

            base.OnDispose();
        }

        public void EndEffect(Card card)
        {
            CheckThis();

            _enemyEffectsHandler.EndEffect(card);
            _playerEffectsHandler.EndEffect(card);
        }

        public bool IsActiveLengthyEffectCapableWinAlone()
        {
            CheckThis();

            return _enemyEffectsHandler.IsActiveLengthyEffectCapableWinAlone() || _playerEffectsHandler.IsActiveLengthyEffectCapableWinAlone();
        }
    }
}