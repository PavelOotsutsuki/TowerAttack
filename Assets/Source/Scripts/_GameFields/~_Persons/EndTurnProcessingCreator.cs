using System.Threading;
using GameFields.EndTurnButtons;
using GameFields.Persons.EffectHandlers;
using Tools;

namespace GameFields.Persons
{
    public class EndTurnProcessingCreator : TowerAttackDisposableClass
    {
        private IEndTurnButtonStateWatcher _endTurnButtonStateWatcher; // readonly
        private InteractionActivator _interactionActivator; // readonly
        private PersonEffectsHandler _personEffectsHandler; // readonly

        public EndTurnProcessingCreator(IEndTurnButtonStateWatcher endTurnButtonStateWatcher, InteractionActivator interactionActivator, PersonEffectsHandler personEffectsHandler)
        {
            _endTurnButtonStateWatcher = endTurnButtonStateWatcher;
            _interactionActivator = interactionActivator;
            _personEffectsHandler = personEffectsHandler;
        }

        protected override void OnDispose()
        {
            _endTurnButtonStateWatcher = null;
            _interactionActivator = null;
            _personEffectsHandler = null;

            base.OnDispose();
        }

        internal EndTurnProcessing Create(CancellationToken turnToken)
        {
            CheckThis();

            return new EndTurnProcessing(_endTurnButtonStateWatcher, _interactionActivator, _personEffectsHandler, turnToken);
        }
    }
}