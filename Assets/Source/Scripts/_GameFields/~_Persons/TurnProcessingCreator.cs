using System.Threading;
using Tools;

namespace GameFields.Persons
{
    public class TurnProcessingCreator : TowerAttackDisposableClass
    {
        private InteractionActivator _interactionActivator; // readonly
        private SkipTurnChecker _skipTurnChecker; // readonly

        public TurnProcessingCreator(InteractionActivator interactionActivator, SkipTurnChecker skipTurnChecker)
        {
            _interactionActivator = interactionActivator;
            _skipTurnChecker = skipTurnChecker;
        }

        protected override void OnDispose()
        {
            _skipTurnChecker.Dispose();

            _interactionActivator = null;
            _skipTurnChecker = null;

            base.OnDispose();
        }

        internal TurnProcessing Create(CancellationToken turnToken)
        {
            CheckThis();

            return new TurnProcessing(_interactionActivator, _skipTurnChecker, turnToken);
        }
    }
}