using UnityEngine;
using Tools;
using GameFields.StartFights;
using GameFields.Persons;
using Tools.Utils.FillComponents;
using System.Collections.Generic;
using Zenject;
using GameFields.EndFights;
using GameFields.Seats;
using Tools;
using System;
using System.Threading;
using Servers;
using Cysharp.Threading.Tasks;

namespace GameFields
{
    public class GameField : TowerAttackMonoBehaviour, IActivatable, IAutomaticFillComponents
    {
        [SerializeField] private StartFight _startFight;
        [SerializeField] private EndFight _endFight;
        //[SerializeField] private AudioClip _backgroundMusic;
        [Inject] private DBRoot _dBRoot;
        [Inject] private FightProcessDBManager _fightProcessDBManager;

        private FightStepsController _fightStepsController;
        private Fight _fight;

        private WeakReference _weakRef_Fight;
        private WeakReference _weakRef_StartFight;
        private WeakReference _weakRef_EndFight;
        private WeakReference _weakRef_FightStepsController;

        private bool _isInit = false;

        public void Init(PersonsState personsState, EnemyAI enemyAI, SignalBus bus,
            IActivatable soundRootActivatable, IActivatable fightButtonsActivator, Action onDestroyPrefab,
            CancellationToken gameFieldToken, CancellationToken fightToken, CancellationTokenSource fightCTS,
            TurnToken turnToken, FightDrawResultManager fightDrawResultManager)
        {
            if (_isInit)
                throw new Exception($"Объект {GetType().Name} уже проинициализирован!");

            _isInit = true;
            // if (_isDisposed)
            //     throw new ObjectDisposedException(GetType().Name);

            // _isDisposed = false;
            _startFight.Init(enemyAI, gameFieldToken);

            FightResult fightResult = new FightResult();
            _fight = new Fight(personsState, fightResult, bus, soundRootActivatable, fightButtonsActivator,
                fightToken, turnToken, _dBRoot, _fightProcessDBManager, fightDrawResultManager);

            _weakRef_Fight = new WeakReference(_fight);
            _weakRef_StartFight = new WeakReference(_startFight);
            _weakRef_EndFight = new WeakReference(_endFight);
            _weakRef_FightStepsController = new WeakReference(_fightStepsController);

            _endFight.Init(fightResult, onDestroyPrefab, gameFieldToken, fightCTS, _fightProcessDBManager);
            _fightStepsController = new FightStepsController(_startFight, _fight, _endFight, gameFieldToken);
            _startFight = null; // Отдал и забыл

            //_fightStepsController.NextStep();
            //_fightStepsController.StartStep();
        }

        public void Activate()
        {
            if (_isInit == false)
                throw new Exception($"Объект {GetType().Name} не проинициализирован!");

            _fightStepsController.StartStep();
        }

        private void OnDestroy()
        {
            _fight.Dispose();
            _fightStepsController.Dispose();

            _fight = null;
            _fightStepsController = null;
            _startFight = null;
            _endFight = null;
            _dBRoot = null; // Не обязательно
            _fightProcessDBManager = null; // Не обязательно

            UniTask.Delay(2000).ContinueWith(() =>
            {
                GC.Collect();

                if (_weakRef_Fight.IsAlive)
                    Debug.LogError("Fight всё ещё жив! Кто-то держит ссылку.");
                else
                    Debug.Log("Fight успешно собран GC.");

                if (_weakRef_StartFight.IsAlive)
                    Debug.LogError("StartFight всё ещё жив! Кто-то держит ссылку.");
                else
                    Debug.Log("StartFight успешно собран GC.");

                if (_weakRef_EndFight.IsAlive)
                    Debug.LogError("EndFight всё ещё жив! Кто-то держит ссылку.");
                else
                    Debug.Log("EndFight успешно собран GC.");

                if (_weakRef_FightStepsController.IsAlive)
                    Debug.LogError("FightStepsController всё ещё жив! Кто-то держит ссылку.");
                else
                    Debug.Log("FightStepsController успешно собран GC.");
            }).Forget();
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(GameField))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineStartFight(),
                DefineEndFight()
            };

            return list;
        }

        [ContextMenu(nameof(DefineStartFight))]
        private ComponentAttachInfo DefineStartFight()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _startFight, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineEndFight))]
        private ComponentAttachInfo DefineEndFight()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _endFight, ComponentLocationTypes.InScene);
        }
        #endregion
    }
}