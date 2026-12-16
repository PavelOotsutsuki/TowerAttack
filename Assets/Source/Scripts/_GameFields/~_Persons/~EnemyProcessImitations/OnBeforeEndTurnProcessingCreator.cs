using System.Threading;
using GameFields.Persons.EffectHandlers;
using Tools;

namespace GameFields.Persons.EnemyProcessImitations
{
    public class OnBeforeEndTurnProcessingCreator : TowerAttackDisposableClass
    {
        private InteractionActivator _interactionActivator; // readonly
        private PersonEffectsHandler _personEffectsHandler; // readonly

        public OnBeforeEndTurnProcessingCreator(InteractionActivator interactionActivator, PersonEffectsHandler personEffectsHandler)
        {
            _interactionActivator = interactionActivator;
            _personEffectsHandler = personEffectsHandler;
        }

        protected override void OnDispose()
        {
            _interactionActivator = null;
            _personEffectsHandler = null;

            base.OnDispose();
        }

        internal OnBeforeEndTurnProcessing Create(CancellationToken turnToken)
        {
            CheckThis();

            return new OnBeforeEndTurnProcessing(_interactionActivator, _personEffectsHandler, turnToken);
        }
    }
}