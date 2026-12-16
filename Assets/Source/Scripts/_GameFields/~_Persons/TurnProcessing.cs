using System.Threading;
using Cysharp.Threading.Tasks;
using Tools.InputSettings;

namespace GameFields.Persons
{
    internal class TurnProcessing : PersonStep, IInputLogicObject
    {
        private SkipTurnChecker _skipTurnChecker; // readonly

        private bool _isComplete;
        private bool _isManualComplete;

        public TurnProcessing(InteractionActivator interactionActivator, SkipTurnChecker skipTurnChecker, CancellationToken turnToken) : base(interactionActivator, turnToken)
        {
            _skipTurnChecker = skipTurnChecker;

            _isComplete = false;
            _isManualComplete = false;
        }

        protected override void OnDispose()
        {
            _skipTurnChecker = null;

            base.OnDispose();
        }

        public override bool IsComplete { get { CheckThis(); return _isComplete; } }

        protected override void OnStartStep()
        {
            _skipTurnChecker.Activate();

            _isComplete = false;
            _isManualComplete = false;

            WaitingEndTurnButtonClick().Forget();
        }

        public void Completed()
        {
            CheckThis();

            _isManualComplete = true;
        }

        private async UniTask WaitingEndTurnButtonClick()
        {
            //yield return new WaitUntil(() => _buttonActivator.EndTurnClicked == false);
            await UniTask.WaitUntil(() => _skipTurnChecker.CanSkip || _isManualComplete == true, cancellationToken: Token);

            _isComplete = true;
        }
    }
}