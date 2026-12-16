using Tools;

namespace GameFields.Persons
{
    public class LoseActionsRoot : TowerAttackDisposableClass
    {
        private LoseActions _playerLoseActions; // readonly
        private LoseActions _enemyLoseActions; // readonly

        public LoseActionsRoot(LoseActions playerLoseActions, LoseActions enemyLoseActions)
        {
            _playerLoseActions = playerLoseActions;
            _enemyLoseActions = enemyLoseActions;
        }

        protected override void OnDispose()
        {
            _playerLoseActions.Dispose();
            _enemyLoseActions.Dispose();

            _playerLoseActions = null;
            _enemyLoseActions = null;

            base.OnDispose();
        }

        public void Capitulate(Person person, CancellationTokenData cancellationTokenData)
        {
            CheckThis();

            switch (person)
            {
                case EnemyAI:
                    _enemyLoseActions.Activate(cancellationTokenData);
                    break;
                case Player:
                    _playerLoseActions.Activate(cancellationTokenData);
                    break;
                default:
                    throw new System.Exception("Неизвестный тип персонажа");
            }
        }
    }
}