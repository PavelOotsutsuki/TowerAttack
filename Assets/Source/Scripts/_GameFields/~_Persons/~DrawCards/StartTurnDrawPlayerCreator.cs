using System.Threading;
using Tools;

namespace GameFields.Persons.DrawCards
{
    public class StartTurnDrawPlayerCreator : TowerAttackDisposableClass
    {
        private InteractionActivator _gameFieldObjectsActivator; // readonly
        private DrawCardRoot _drawCardRoot; // readonly
        private readonly int _countDrawCards;

        public StartTurnDrawPlayerCreator(InteractionActivator gameFieldObjectsActivator, DrawCardRoot drawCardRoot, int countDrawCards)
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

        internal StartTurnDrawPlayer Create(CancellationToken turnToken)
        {
            CheckThis();

            return new StartTurnDrawPlayer(_gameFieldObjectsActivator, _drawCardRoot, _countDrawCards, turnToken);
        }
    }
}