using System.Threading;

namespace GameFields.Persons
{
    internal class StartPlayerTurnView : PersonStep
    {
        private StartPlayerTurnLabel _label; // readonly

        public StartPlayerTurnView(InteractionActivator interactionActivator, StartPlayerTurnLabel label, CancellationToken turnToken)
            : base(interactionActivator, turnToken)
        {
            _label = label;
        }

        protected override void OnDispose()
        {
            _label = null;

            base.OnDispose();
        }

        public override bool IsComplete { get { CheckThis(); return _label.IsComplete; } }

        protected override void OnStartStep()
        {
            _label.Activate();
        }
    }
}