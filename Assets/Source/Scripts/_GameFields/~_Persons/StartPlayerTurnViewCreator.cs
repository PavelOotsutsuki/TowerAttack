using System.Threading;
using Tools;

namespace GameFields.Persons
{
    public class StartPlayerTurnViewCreator : TowerAttackDisposableClass
    {
        private InteractionActivator _interactionActivator; // readonly
        private StartPlayerTurnLabel _label; // readonly

        public StartPlayerTurnViewCreator(InteractionActivator interactionActivator, StartPlayerTurnLabel label)
        {
            _interactionActivator = interactionActivator;
            _label = label;
        }

        protected override void OnDispose()
        {
            _interactionActivator = null;
            _label = null;

            base.OnDispose();
        }

        internal StartPlayerTurnView Create(CancellationToken turnToken)
        {
            CheckThis();

            return new StartPlayerTurnView(_interactionActivator, _label, turnToken);
        }
    }
}