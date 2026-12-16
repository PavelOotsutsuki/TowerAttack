using System.Threading;
using Cysharp.Threading.Tasks;
using Tools;

namespace GameFields.Persons
{
    internal abstract class CardActionProcessing : PersonStep
    {
        private ICompletable _completable; // readonly
        private bool _isComplete;

        public CardActionProcessing(InteractionActivator interactionActivator, ICompletable completable, CancellationToken token) : base(interactionActivator, token)
        {
            _isComplete = false;

            _completable = completable;
        }

        protected override void OnDispose()
        {
            _completable = null;

            base.OnDispose();
        }

        public override bool IsComplete { get { CheckThis(); return _isComplete; } }

        protected override void OnStartStep()
        {
            _isComplete = false;

            WaitingEndAttack().Forget();
        }

        private async UniTask WaitingEndAttack()
        {
            await UniTask.WaitUntil(() => _completable.IsComplete, cancellationToken: Token);

            _isComplete = true;

            // Dispose();
        }
    }
}