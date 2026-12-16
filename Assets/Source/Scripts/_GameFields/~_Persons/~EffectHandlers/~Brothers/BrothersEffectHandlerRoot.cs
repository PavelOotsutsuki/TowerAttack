using Tools;

namespace GameFields.Persons.EffectHandlers.Brothers
{
    public class BrothersEffectHandlerRoot : TowerAttackDisposableClass
    {
        private BrothersEffectHandler _playerBrothersEffectHandler; // readonly
        private BrothersEffectHandler _enemyBrothersEffectHandler; // readonly

        public BrothersEffectHandlerRoot(BrothersEffectHandler playerBrothersEffectHandler,
            BrothersEffectHandler enemyBrothersEffectHandler)
        {
            _playerBrothersEffectHandler = playerBrothersEffectHandler;
            _enemyBrothersEffectHandler = enemyBrothersEffectHandler;
        }

        protected override void OnDispose()
        {
            // Dispose-ятся в PersonEffectsHandler
            _playerBrothersEffectHandler = null;
            _enemyBrothersEffectHandler = null;

            base.OnDispose();
        }

        public void Upgrade(int increaseValue)
        {
            CheckThis();

            _playerBrothersEffectHandler.Upgrade(increaseValue);
            _enemyBrothersEffectHandler.Upgrade(increaseValue);
        }
    }
}