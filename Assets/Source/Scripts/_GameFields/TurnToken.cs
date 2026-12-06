using System;
using System.Threading;
using Tools.Utils;
using UnityEngine;
using Tools;

namespace GameFields
{
    public class TurnToken : IDisposable
    {
        private readonly CancellationToken _fightToken;
        private CancellationTokenSource _turnCTS;

        private bool _isDisposed;

        public TurnToken(CancellationToken fightToken)
        {
            _fightToken = fightToken;

            _turnCTS = null;
        }

        public void CreateNewTurnToken()
        {
            if (_isDisposed)
                throw new Exception($"Object Disposed: {GetType().Name}");

            Utils.DestroyCTS(ref _turnCTS);

            _turnCTS = CancellationTokenSource.CreateLinkedTokenSource(_fightToken);
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                Debug.LogError($"Лишний Dispose() {GetType().Name}-а");
                return;
            }

            _isDisposed = true;
            Debug.Log($"Dispose: {GetType().Name}()");

            Utils.DestroyCTS(ref _turnCTS);
        }

        ~TurnToken()
        {
            Debug.Log($"Destructor: {GetType().Name}()");
        }

        public CancellationToken Token => _turnCTS.Token;
        public bool HasSource => _turnCTS != null;
    }
}