using System.Threading;
using Tools;

namespace GameFields.Persons
{
    public class EnemySkipTurnViewCreator : TowerAttackDisposableClass
    {
        private InteractionActivator _interactionActivator; // readonly
        private SkipTurnLabel _label; // readonly

        public EnemySkipTurnViewCreator(InteractionActivator interactionActivator, SkipTurnLabel label)
        {
            _interactionActivator = interactionActivator;
            _label = label;
        }

        internal EnemySkipTurnView Create(CancellationToken turnToken)
        {
            CheckThis();

            return new EnemySkipTurnView(_interactionActivator, _label, turnToken);
        }
    }
}
