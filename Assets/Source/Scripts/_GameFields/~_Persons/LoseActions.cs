using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFields.Persons.Hands;
using GameFields.Persons.Towers;
using GameFields.Signals;
using Servers;
using Tools;
using Zenject;

namespace GameFields.Persons
{
    public class LoseActions : TowerAttackDisposableClass, IActivatable<CancellationTokenData>
    {
        private bool _isActive;

        private IBoomTower _boomedTower; // readonly
        private IPersonObject _loser; // readonly
        private IHandBlockable _hand; // readonly
        private SignalBus _bus; // readonly
        private IDeactivatable _inputRoot; // readonly
        private IDeactivatable _fightMenu; // readonly
        private IDeactivatable _fightButtonsActivator; // readonly
        private ISoundController _soundController; // readonly
        private DBRoot _dBRoot; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly

        public LoseActions(IBoomTower boomedTower, IPersonObject loser, IHandBlockable handBlockable, SignalBus bus,
            IDeactivatable inputRoot, IDeactivatable fightMenu, IDeactivatable fightButtonsActivator, ISoundController soundController,
            DBRoot dBRoot, FightProcessDBManager fightProcessDBManager)
        {
            _boomedTower = boomedTower;
            _loser = loser;
            _hand = handBlockable;
            _bus = bus;
            _inputRoot = inputRoot;
            _fightMenu = fightMenu;
            _fightButtonsActivator = fightButtonsActivator;
            _soundController = soundController;
            _dBRoot = dBRoot;
            _fightProcessDBManager = fightProcessDBManager;

            _isActive = false;
        }

        public void Activate(CancellationTokenData data)
        {
            CheckThis();

            if (_isActive)
                return;

            _isActive = true;

            Activating(data.Token).Forget();
        }

        protected override void OnDispose()
        {
            _boomedTower = null;
            _loser = null;
            _hand = null;
            _bus = null;
            _inputRoot = null;
            _fightMenu = null;
            _fightButtonsActivator = null;
            _soundController = null;
            _dBRoot = null;
            _fightProcessDBManager = null;

            base.OnDispose();
        }

        private async UniTask Activating(CancellationToken token)
        {
            _inputRoot.Deactivate();
            _fightMenu.Deactivate();
            _fightButtonsActivator.Deactivate();
            _hand.ForciblyBlock();
            _boomedTower.Boom();
            _soundController.Stop();

            DateTime before = DateTime.UtcNow;
            bool? result = _loser switch
            {
                IEnemyAIObject => true,
                IPlayerObject => false,
                _ => null
            };

            await _dBRoot.FinishFightWithBot(result, _fightProcessDBManager.LogCounter, token);

            int timeAfterMilliseconds = Convert.ToInt32((DateTime.UtcNow - before).TotalMilliseconds);

            if (5000 - timeAfterMilliseconds > 0)
                await UniTask.Delay(5000 - timeAfterMilliseconds, cancellationToken: token);

            _bus.Fire(new PersonWinSignal(_loser));
        }
    }
}