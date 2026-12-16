using System.Collections.Generic;
using Tools;
using GameFields.Persons.EffectHandlers.Slimes;
using GameFields.Persons.EffectHandlers.Curses;
using GameFields.Persons.EffectHandlers.Fires;
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using GameFields.Persons.EffectHandlers.Brothers;
using GameFields.Persons.EffectHandlers.Scarecrows;
using Cards;
using GameFields.Persons.EffectHandlers.FatesInevitabilities;
using System.Threading;

namespace GameFields.Persons.EffectHandlers
{
    public class PersonEffectsHandler : TowerAttackDisposableClass
    {
        private GnomeEffectHandler _gnomeEffectHandler; // readonly
        private SlimeEffectHandler _slimeEffectHandler; // readonly
        private CurseEffectHandler _curseEffectHandler; // readonly
        private FireEffectHandler _fireEffectHandler; // readonly
        private DoubleEffectHandler _doubleEffectHandler; // readonly
        private SkipTurnEffectHandler _skipTurnEffectHandler; // readonly
        private FatesInevitabilityHandler _fatesInevitabilityHandler; // readonly
        private JusticeBullEffectHandler _justiceBullEffectHandler; // readonly
        private BrothersEffectHandler _brothersEffectHandler; // readonly
        private ScarecrowEffectHandler _scarecrowEffectHandler; // readonly
        private WiseMonkEffectHandler _wiseMonkEffectHandler; // readonly
        private FalsePrinceEffectHandler _falsePrinceEffectHandler; // readonly
        private FallenGuardianEffectHandler _fallenGuardianEffectHandler; // readonly

        private IReadOnlyList<ILengthyEffectHandler> _lengthyEffectHandlers; // readonly

        public PersonEffectsHandler(GnomeEffectHandler gnomeEffectHandler, SlimeEffectHandler slimeEffectHandler,
            CurseEffectHandler curseEffectHandler, FireEffectHandler fireEffectHandler, DoubleEffectHandler doubleEffectHandler,
            SkipTurnEffectHandler skipTurnEffectHandler, FatesInevitabilityHandler fatesInevitabilityHandler,
            JusticeBullEffectHandler justiceBullEffectHandler, BrothersEffectHandler brothersEffectHandler,
            ScarecrowEffectHandler scarecrowEffectHandler, WiseMonkEffectHandler wiseMonkEffectHandler,
            FalsePrinceEffectHandler falsePrinceEffectHandler, FallenGuardianEffectHandler fallenGuardianEffectHandler)
        {
            _gnomeEffectHandler = gnomeEffectHandler;
            _slimeEffectHandler = slimeEffectHandler;
            _curseEffectHandler = curseEffectHandler;
            _fireEffectHandler = fireEffectHandler;
            _doubleEffectHandler = doubleEffectHandler;
            _skipTurnEffectHandler = skipTurnEffectHandler;
            _fatesInevitabilityHandler = fatesInevitabilityHandler;
            _justiceBullEffectHandler = justiceBullEffectHandler;
            _brothersEffectHandler = brothersEffectHandler;
            _scarecrowEffectHandler = scarecrowEffectHandler;
            _wiseMonkEffectHandler = wiseMonkEffectHandler;
            _falsePrinceEffectHandler = falsePrinceEffectHandler;
            _fallenGuardianEffectHandler = fallenGuardianEffectHandler;

            _lengthyEffectHandlers = new List<ILengthyEffectHandler>()
            {
                _slimeEffectHandler,
                _curseEffectHandler,
                _fireEffectHandler,
                _doubleEffectHandler,
                _skipTurnEffectHandler,
                _fatesInevitabilityHandler,
                _wiseMonkEffectHandler
            };
        }

        protected override void OnDispose()
        {
            _gnomeEffectHandler.Dispose();
            _slimeEffectHandler.Dispose();
            _curseEffectHandler.Dispose();
            _fireEffectHandler.Dispose();
            _doubleEffectHandler.Dispose();
            _skipTurnEffectHandler.Dispose();
            _fatesInevitabilityHandler.Dispose();
            _justiceBullEffectHandler.Dispose();
            _brothersEffectHandler.Dispose();
            _scarecrowEffectHandler.Dispose();
            _wiseMonkEffectHandler.Dispose();
            _falsePrinceEffectHandler.Dispose();
            _fallenGuardianEffectHandler.Dispose();

            _gnomeEffectHandler = null;
            _slimeEffectHandler = null;
            _curseEffectHandler = null;
            _fireEffectHandler = null;
            _doubleEffectHandler = null;
            _skipTurnEffectHandler = null;
            _fatesInevitabilityHandler = null;
            _justiceBullEffectHandler = null;
            _brothersEffectHandler = null;
            _scarecrowEffectHandler = null;
            _wiseMonkEffectHandler = null;
            _falsePrinceEffectHandler = null;
            _fallenGuardianEffectHandler = null;

            _lengthyEffectHandlers = null;

            base.OnDispose();
        }

        public GnomeEffectHandler GnomeEffectCounter { get { CheckThis(); return _gnomeEffectHandler; } }
        public SlimeEffectHandler SlimeEffectHandler { get { CheckThis(); return _slimeEffectHandler; } }
        public CurseEffectHandler CurseEffectHandler { get { CheckThis(); return _curseEffectHandler; } }
        public FireEffectHandler FireEffectHandler { get { CheckThis(); return _fireEffectHandler; } }
        public DoubleEffectHandler DoubleEffectHandler { get { CheckThis(); return _doubleEffectHandler; } }
        public SkipTurnEffectHandler SkipTurnEffectHandler { get { CheckThis(); return _skipTurnEffectHandler; } }
        public FatesInevitabilityHandler FatesInevitabilityHandler { get { CheckThis(); return _fatesInevitabilityHandler; } }
        public JusticeBullEffectHandler JusticeBullEffectHandler { get { CheckThis(); return _justiceBullEffectHandler; } }
        public BrothersEffectHandler BrothersEffectHandler { get { CheckThis(); return _brothersEffectHandler; } }
        public ScarecrowEffectHandler ScarecrowEffectHandler { get { CheckThis(); return _scarecrowEffectHandler; } }
        public WiseMonkEffectHandler WiseMonkEffectHandler { get { CheckThis(); return _wiseMonkEffectHandler; } }
        public FalsePrinceEffectHandler FalsePrinceEffectHandler { get { CheckThis(); return _falsePrinceEffectHandler; } }
        public FallenGuardianEffectHandler FallenGuardianEffectHandler { get { CheckThis(); return _fallenGuardianEffectHandler; } }

        public void OnStartTurn()
        {
            CheckThis();

            _curseEffectHandler.OnStartTurn();
            _slimeEffectHandler.OnStartTurn();
            //_fireEffectHandler.OnStartTurn();
        }

        //public void OnEndTurn()
        //{
        //    //_doubleEffectHandler.OnEndTurn();
        //    //_skipTurnEffectHandler.OnEndTurn();
        //}

        public void EndEffect(Card card)
        {
            CheckThis();

            for (int i = 0; i < _lengthyEffectHandlers.Count; i++)
            {
                _lengthyEffectHandlers[i].EndEffect(card);
            }
        }

        public void BeforeEndTurn(Action callback, CancellationToken token)
        {
            CheckThis();
            //callback.Invoke();
            //return;

            CallbackHandler fatesInevitabilityHandlerCallbackHandler = new CallbackHandler();
            _fatesInevitabilityHandler.BeforeEndTurn(fatesInevitabilityHandlerCallbackHandler, token);

            List<ICompletable> completables = new List<ICompletable>();

            completables.Add(fatesInevitabilityHandlerCallbackHandler);

            WaitingAllBeforeEndTurnActions(completables, callback, token).Forget();
        }

        public bool IsActiveLengthyEffectCapableWinAlone()
        {
            CheckThis();

            return _fatesInevitabilityHandler.IsActive;
        }

        private async UniTask WaitingAllBeforeEndTurnActions(IEnumerable<ICompletable> completables, Action callback, CancellationToken token)
        {
            await UniTask.WaitUntil(() => completables.Any(c => c.IsComplete == false) == false, cancellationToken: token);

            callback?.Invoke();
        }
    }
}