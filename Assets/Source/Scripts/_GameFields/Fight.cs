using GameFields.Persons;
using Cysharp.Threading.Tasks;
using Zenject;
using GameFields.Signals;
using GameFields.EndFights;
using System;
using Tools;
using System.Threading;
using System.Reflection;
using UnityEngine;
using Servers;

namespace GameFields
{
    internal class Fight : TowerAttackDisposableClass, IFightStep//, IWinnerSetter
    {
        private const int MaxTurns = 100;
        private const float DelayBeforeStartTurn = 3f;

        private FightResult _fightResult; //readonly
        private PersonsState _personsState; // readonly
        private SignalBus _bus; // readonly

        private IActivatable _soundRootActivatable; // readonly
        private IActivatable _fightButtonsActivator; // readonly
        private readonly CancellationToken _fightToken;
        private TurnToken _turnToken;// readonly
        private DBRoot _dBRoot;// readonly
        private FightProcessDBManager _fightProcessDBManager;// readonly
        private FightDrawResultManager _fightDrawResultManager;// readonly

        private static int _turnNumber;

        public Fight(PersonsState personsState, FightResult fightResult, SignalBus bus,
            IActivatable soundRootActivatable, IActivatable fightButtonsActivator, CancellationToken fightToken,
            TurnToken turnToken, DBRoot dBRoot, FightProcessDBManager fightProcessDBManager, FightDrawResultManager fightDrawResultManager)
        {
            _personsState = personsState;
            _fightResult = fightResult;

            _turnNumber = 0;

            IsComplete = false;

            _bus = bus;
            _bus.Subscribe<PersonWinSignal>(SetWinner);

            _soundRootActivatable = soundRootActivatable;
            _fightButtonsActivator = fightButtonsActivator;
            _fightToken = fightToken;
            _turnToken = turnToken;
            _dBRoot = dBRoot;
            _fightProcessDBManager = fightProcessDBManager;
            _fightDrawResultManager = fightDrawResultManager;
        }

        protected override void OnDispose()
        {
            _bus.Unsubscribe<PersonWinSignal>(SetWinner);
            _turnToken.Dispose();
            _fightDrawResultManager.Dispose();

            _turnNumber = 0; // Ебать как обязательно, может юзаться без создания объекта Fight!     

            _fightResult = null;
            _personsState = null;
            _bus = null;
            _soundRootActivatable = null;
            _fightButtonsActivator = null;
            _turnToken = null;
            _dBRoot = null;
            _fightProcessDBManager = null;
            _fightDrawResultManager = null;

            base.OnDispose();
        }

        public static int TurnNumber => _turnNumber; // статика, поэтому без проверок
        public bool IsComplete { get; private set; }

        private ITurnStep ActivePerson { get { CheckThis(); return _personsState.Active; } }
        private bool TurnsIsOut { get { CheckThis(); return _turnNumber >= MaxTurns; } }

        public void StartStep()
        {
            CheckThis();
            //GC.Collect();
            _turnNumber++;

            _soundRootActivatable.Activate();
            _fightButtonsActivator.Activate();

            StartTurn(_fightToken).Forget();
        }

        private void SetWinner(PersonWinSignal signal)
        {
            IPersonObject loser = signal.Loser;

            if (loser is IPlayerObject)
            {
                _fightResult.SetEnemyWin();
            }
            else if (loser is IEnemyAIObject)
            {
                _fightResult.SetPlayerWin();
            }
            else
            {
                throw new Exception("Unknown winner");
            }

            IsComplete = true;
        }

        private async UniTask StartTurn(CancellationToken token)
        {
            try
            {
                await UniTask.WaitForSeconds(DelayBeforeStartTurn, cancellationToken: token);

                while (_fightResult.IsEmpty)
                {
                    _turnToken.CreateNewTurnToken();
                    ActivePerson.StartStep();

                    await UniTask.WaitUntil(() => ActivePerson.IsComplete || IsComplete == true, cancellationToken: token);

                    NextTurn();
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"ОТМЕНА ТОКЕНА: {MethodBase.GetCurrentMethod().DeclaringType.Name}: {GetType().Name}");
            }
            finally
            {
                Dispose();
                // _turnToken.Dispose();
                // _fightDrawResultManager.Dispose();
            }
        }

        private void NextTurn()
        {
            //_seatPool.Collect();
            CheckThis();

            ActivePerson.FinishTurn();
            _turnNumber++;

            if (TurnsIsOut || _fightDrawResultManager.IsDrawResult)
            {
                SettingDraw(_fightToken).Forget();
            }
            else
            {
                //if (_personsState.Deactive is Player)
                //{
                //    Debug.Log("Player: " + _personsState.Deactive.LastEffect.ToString());
                //    Debug.Log("Enemy: " + _personsState.Active.LastEffect.ToString());
                //}
                //else
                //{
                //    Debug.Log("Player: " + _personsState.Active.LastEffect.ToString());
                //    Debug.Log("Enemy: " + _personsState.Deactive.LastEffect.ToString());
                //}

                _personsState.Switch();
            }
        }

        private async UniTask SettingDraw(CancellationToken token)
        {
            _fightResult.SetDraw(); // Сначала это чтобы было IsEmpty и ход не начался
            //await UniTask.WaitUntil(() => _fightProcessDBManager.IsComplete, cancellationToken: token);
            await _dBRoot.FinishFightWithBot(null, _fightProcessDBManager.LogCounter, token);

            IsComplete = true;
        }
    }
}