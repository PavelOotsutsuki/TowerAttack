using System.Threading;
using Tools;

namespace GameFields.Persons.DrawCards
{
    public class StartTurnDrawEnemyAICreator : TowerAttackDisposableClass
    {
        private InteractionActivator _gameFieldObjectsActivator; // readonly
        private DrawCardRoot _drawCardRoot; // readonly
        private readonly int _countDrawCards;

        public StartTurnDrawEnemyAICreator(InteractionActivator gameFieldObjectsActivator, DrawCardRoot drawCardRoot, int countDrawCards)
        {
            _gameFieldObjectsActivator = gameFieldObjectsActivator;
            _drawCardRoot = drawCardRoot;
            _countDrawCards = countDrawCards;
        }

        protected override void OnDispose()
        {
            _gameFieldObjectsActivator = null;
            _drawCardRoot = null;

            base.OnDispose();
        }

        internal StartTurnDrawEnemyAI Create(CancellationToken turnToken)
        {
            CheckThis();

            return new StartTurnDrawEnemyAI(_gameFieldObjectsActivator, _drawCardRoot, _countDrawCards, turnToken);
        }
    }
}