using System.Threading;

namespace GameFields.Persons
{
    internal abstract class SkipTurnView : PersonStep
    {
        private SkipTurnLabel _label; // readonly

        public SkipTurnView(InteractionActivator interactionActivator, SkipTurnLabel label, CancellationToken turnToken)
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