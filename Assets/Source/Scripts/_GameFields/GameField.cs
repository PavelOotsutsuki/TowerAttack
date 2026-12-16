using UnityEngine;
using Tools;
using GameFields.StartFights;
using GameFields.Persons;
using Tools.Utils.FillComponents;
using System.Collections.Generic;
using Zenject;
using GameFields.EndFights;
using System;
using System.Threading;
using Servers;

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
        // private Fight _fight;

        public void Init(PersonsState personsState, EnemyAI enemyAI, SignalBus bus,
            IActivatable soundRootActivatable, IActivatable fightButtonsActivator, Action onDestroyPrefab,
            CancellationToken gameFieldToken, CancellationToken fightToken, CancellationTokenSource fightCTS,
            TurnToken turnToken, FightDrawResultManager fightDrawResultManager)
        {
            StartInit();

            _startFight.Init(enemyAI, gameFieldToken);

            FightResult fightResult = new FightResult();
            Fight fight = new Fight(personsState, fightResult, bus, soundRootActivatable, fightButtonsActivator,
                fightToken, turnToken, _dBRoot, _fightProcessDBManager, fightDrawResultManager);

            _endFight.Init(fightResult, onDestroyPrefab, gameFieldToken, fightCTS, _fightProcessDBManager);
            _fightStepsController = new FightStepsController(_startFight, fight, _endFight, gameFieldToken);
            _startFight = null; // Отдал и забыл

            //_fightStepsController.NextStep();
            //_fightStepsController.StartStep();
        }

        protected override void OnBeforeDestroy()
        {
            // _fight.Dispose();
            _fightStepsController.Dispose();

            _startFight = null; // Уже давно о нем забыли, но все равно оставим
            _endFight = null;
            _dBRoot = null;
            _fightProcessDBManager = null;
            // _fight = null;
            _fightStepsController = null;

            base.OnBeforeDestroy();
        }

        public void Activate()
        {
            CheckThis();

            _fightStepsController.StartStep();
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