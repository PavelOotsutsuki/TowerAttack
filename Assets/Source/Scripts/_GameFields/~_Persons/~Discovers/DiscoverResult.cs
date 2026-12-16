using System;
using Cards.Views;
using Tools;

namespace GameFields.Persons.Discovers
{
    public class DiscoverResult : TowerAttackDisposableClass, ICompletable
    {
        private Action<IDiscoverable> _callbackAfterSetResult; // readonly
        private Action<IDiscoverable> _callbackAfterSetComplete; // readonly

        public DiscoverResult(Action<IDiscoverable> callbackAfterSetResult = null, Action<IDiscoverable> callbackAfterSetComplete = null)
        {
            Result = null;
            IsComplete = false;

            _callbackAfterSetResult = callbackAfterSetResult;
            _callbackAfterSetComplete = callbackAfterSetComplete;
        }

        protected override void OnDispose()
        {
            _callbackAfterSetResult = null;
            _callbackAfterSetComplete = null;
            Result = null;

            base.OnDispose();
        }

        public IDiscoverable Result { get; private set; }
        public bool IsComplete { get; private set; }

        public void SetResult(IDiscoverable result)
        {
            CheckThis();

            Result = result;
            _callbackAfterSetResult?.Invoke(Result);
        }

        public void SetComplete()
        {
            CheckThis();

            if (Result == null)
                throw new Exception("Нельзя задать complete до того как задали result!");

            IsComplete = true;
            _callbackAfterSetComplete?.Invoke(Result);
        }
    }
}