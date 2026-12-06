using System.Threading;

namespace Tools
{
    public abstract class CTSHolder : TowerAttackDisposableClass
    {
        private readonly CancellationToken _token;

        private CancellationTokenSource _CTS;

        public CTSHolder(CancellationTokenSource CTS)
        {
            _CTS = CTS;
            _token = _CTS.Token;
        }

        protected override void OnDispose()
        {
            base.OnDispose();

            Utils.Utils.DestroyCTS(ref _CTS);
        }

        public CancellationTokenSource ExtractCTS()
        {
            CheckThis();

            if (_CTS == null)
                throw new System.Exception("Ошибка извлечения токена");

            CancellationTokenSource CTS = _CTS;
            _CTS = null;

            return CTS;
        }

        public CancellationToken Token
        {
            get
            {
                CheckThis();

                return _token;
            }
        }
    }
}