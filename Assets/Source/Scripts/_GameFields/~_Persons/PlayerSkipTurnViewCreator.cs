using System.Threading;
using Tools;

namespace GameFields.Persons
{
    public class PlayerSkipTurnViewCreator : TowerAttackDisposableClass
    {
        private InteractionActivator _interactionActivator; // readonly
        private SkipTurnLabel _label; // readonly

        public PlayerSkipTurnViewCreator(InteractionActivator interactionActivator, SkipTurnLabel label)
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

        internal PlayerSkipTurnView Create(CancellationToken turnToken)
        {
            CheckThis();

            return new PlayerSkipTurnView(_interactionActivator, _label, turnToken);
        }
    }
}