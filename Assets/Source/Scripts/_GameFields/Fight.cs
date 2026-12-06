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
using Tools;
using Servers;

namespace GameFields
{
    internal class Fight : IFightStep, IDisposable//, IWinnerSetter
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

        private bool _isDisposed = false;
        public void Dispose()
        {
            if (_isDisposed)
            {
                Debug.LogError($"Лишний Dispose() {GetType().Name}-а");
                return;
            }

            _isDisposed = true;

            _bus.Unsubscribe<PersonWinSignal>(SetWinner);

            Debug.Log($"Dispose: {GetType().Name}");
            _turnNumber = 0; // Ебать как обязательно, может юзаться без создания объекта Fight!     

            _fightResult = null; // Не обязательно
            _personsState = null; // Не обязательно
            _bus = null; // Не обязательно
            _soundRootActivatable = null; // Не обязательно
            _fightButtonsActivator = null; // Не обязательно
            _turnToken = null; // Не обязательно
            _dBRoot = null; // Не обязательно
            _fightProcessDBManager = null; // Не обязательно
            _fightDrawResultManager = null; // Не обязательно
        }

        ~Fight()
        {
            // _bus.Unsubscribe<PersonWinSignal>(SetWinner);

            Debug.Log($"Destructor: {GetType().Name}");
        }

        public static int TurnNumber => _turnNumber;
        public bool IsComplete { get; private set; }

        private ITurnStep ActivePerson => _personsState.Active;
        private bool TurnsIsOut => _turnNumber >= MaxTurns;

        public void StartStep()
        {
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

                    await UniTask.WaitUntil(() => ActivePerson.IsComplete, cancellationToken: token);

                    NextTurn();
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"ОТМЕНА ТОКЕНА: {MethodBase.GetCurrentMethod().DeclaringType.Name}: {GetType().Name}");
            }
            finally
            {
                _turnToken.Dispose();
            }
        }

        private void NextTurn()
        {
            //_seatPool.Collect();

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