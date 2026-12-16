using System.Threading;
using GameFields.Persons.EffectHandlers;
using Tools.InputSettings;

namespace GameFields.Persons.EnemyProcessImitations
{
    internal class OnBeforeEndTurnProcessing : PersonStep, IInputLogicObject
    {
        private PersonEffectsHandler _personEffectsHandler; // readonly

        private bool _isComplete;

        public OnBeforeEndTurnProcessing(InteractionActivator interactionActivator, PersonEffectsHandler personEffectsHandler, CancellationToken turnToken)
            : base(interactionActivator, turnToken)
        {
            _isComplete = false;
            _personEffectsHandler = personEffectsHandler;
        }

        protected override void OnDispose()
        {
            _personEffectsHandler = null;

            base.OnDispose();
        }

        public override bool IsComplete { get { CheckThis(); return _isComplete; } }

        protected override void OnStartStep()
        {
            _isComplete = false;

            _personEffectsHandler.BeforeEndTurn(() => _isComplete = true, Token);
        }
    }
}