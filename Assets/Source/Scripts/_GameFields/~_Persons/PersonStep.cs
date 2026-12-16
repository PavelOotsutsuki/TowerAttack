using System.Threading;
using Tools;
using Tools.StateMachines;

namespace GameFields.Persons
{
    internal abstract class PersonStep : TowerAttackDisposableClass, IStateMachineState
    {
        protected readonly CancellationToken Token;

        private InteractionActivator _interactionActivator; // readonly

        public PersonStep(InteractionActivator interactionActivator, CancellationToken token)
        {
            _interactionActivator = interactionActivator;
            Token = token;
        }

        protected override void OnDispose()
        {
            _interactionActivator = null;
            
            base.OnDispose();
        }

        public abstract bool IsComplete { get; }

        public void StartStep()
        {
            CheckThis();

            _interactionActivator.SetObjectsStates(this);

            OnStartStep();
        }

        protected abstract void OnStartStep();
    }
}