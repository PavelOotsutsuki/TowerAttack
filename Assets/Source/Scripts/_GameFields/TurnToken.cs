using System.Threading;
using Tools.Utils;
using Tools;

namespace GameFields
{
    public class TurnToken : TowerAttackDisposableClass
    {
        private readonly CancellationToken _fightToken;
        private CancellationTokenSource _turnCTS;

        public TurnToken(CancellationToken fightToken)
        {
            _fightToken = fightToken;

            _turnCTS = null;
        }

        public void CreateNewTurnToken()
        {
            CheckThis();

            Utils.DestroyCTS(ref _turnCTS);

            _turnCTS = CancellationTokenSource.CreateLinkedTokenSource(_fightToken);
        }

        protected override void OnDispose()
        {
            Utils.DestroyCTS(ref _turnCTS);

            base.OnDispose();
        }

        public CancellationToken Token { get { CheckThis(); return _turnCTS.Token; } }
        public bool HasSource { get { CheckThis(); return _turnCTS != null; } }
    }
}