using System.Threading;
using Cysharp.Threading.Tasks;
using GameFields.EndTurnButtons;
using GameFields.Persons.EffectHandlers;
using Tools.InputSettings;

namespace GameFields.Persons
{
    internal class EndTurnProcessing : PersonStep, IInputLogicObject
    {
        private IEndTurnButtonStateWatcher _endTurnButtonStateWatcher; // readonly
        private PersonEffectsHandler _personEffectsHandler; // readonly
        //private readonly IHandBlockable _handBlockable;
        //private readonly GameFieldObjectsActivator _gameFieldObjectsActivator;

        private bool _isComplete;

        public EndTurnProcessing(IEndTurnButtonStateWatcher endTurnButtonStateWatcher,// IHandBlockable handBlockable,
            InteractionActivator interactionActivator, PersonEffectsHandler personEffectsHandler, CancellationToken token) : base(interactionActivator, token)
        {
            _isComplete = false;
            _endTurnButtonStateWatcher = endTurnButtonStateWatcher;
            _personEffectsHandler = personEffectsHandler;
            //_handBlockable = handBlockable;
            //_gameFieldObjectsActivator = gameFieldObjectsActivator;
        }

        protected override void OnDispose()
        {
            _endTurnButtonStateWatcher = null;
            _personEffectsHandler = null;

            base.OnDispose();
        }

        public override bool IsComplete { get { CheckThis(); return _isComplete; } }

        protected override void OnStartStep()
        {
            _isComplete = false;
            //_gameFieldObjectsActivator.Activate();
            //_handBlockable.Unblock();

            WaitingEndTurnButtonClick().Forget();
        }

        private async UniTask WaitingEndTurnButtonClick()
        {
            await UniTask.WaitUntil(() => _endTurnButtonStateWatcher.EndTurnClicked == false, cancellationToken: Token);

            _personEffectsHandler.BeforeEndTurn(BeforeEndCallback, Token);
        }

        private void BeforeEndCallback()
        {
            _isComplete = true;
        }
    }
}