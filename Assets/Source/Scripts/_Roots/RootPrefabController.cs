using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Servers;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using Zenject;

namespace Roots
{
    public class RootPrefabController : TowerAttackMonoBehaviour, IAutomaticFillComponents
    {
        [SerializeField] private SwitchRootPrefabPanel _switchRootPrefabPanel;
        [SerializeField] private StartMenuRootPrefab _startMenuRootPrefab;
        [SerializeField] private GameFieldRootPrefab _gameFieldRootPrefab;
        [Inject] private DBRoot _dBRoot;

        private CancellationToken _gameRootToken;
        private RootPrefab _currentRootPrefab;

        public void Init(DiContainer diContainer, CancellationToken gameRootToken)
        {
            StartInit();

            _gameRootToken = gameRootToken;

            _switchRootPrefabPanel.Init();
            _startMenuRootPrefab.Init(diContainer, StartFight, gameRootToken);
            _gameFieldRootPrefab.Init(diContainer, () => SwitchPrefab(_startMenuRootPrefab, gameRootToken), gameRootToken);
        }

        protected override void OnBeforeDestroy()
        {
            _switchRootPrefabPanel = null;
            _startMenuRootPrefab = null;
            _gameFieldRootPrefab = null;
            _dBRoot = null;
            _currentRootPrefab = null;

            base.OnBeforeDestroy();
        }

        public void SwitchPrefab(RootPrefabType rootPrefabType)
        {
            CheckThis();

            RootPrefab activatingRootPrefab = rootPrefabType switch
            {
                RootPrefabType.StartMenu => _startMenuRootPrefab,
                RootPrefabType.GameField => _gameFieldRootPrefab,
                _ => throw new Exception($"Неизвестный {nameof(RootPrefabType)}: {rootPrefabType}")
            };

            SwitchPrefab(activatingRootPrefab, _gameRootToken);
        }

        private void StartFight(int id_mode)
        {
            CheckThis();
            //StartingFight(id_mode, _gameRootToken).Forget();
            CallbackHandler callbackHandler = new CallbackHandler();

            StartFightWithBot(id_mode, _gameRootToken, callbackHandler).Forget();

            SwitchPrefab(_gameFieldRootPrefab, _gameRootToken, callbackHandler);
        }

        //private async UniTask StartingFight(int id_mode, CancellationToken token)
        //{
        //    CallbackHandler callbackHandler = new CallbackHandler();

        //    StartFightWithBot(id_mode, token, callbackHandler).Forget();

        //    SwitchPrefab(_gameFieldRootPrefab, token, callbackHandler);
        //}

        private async UniTask StartFightWithBot(int id_mode, CancellationToken token, CallbackHandler callbackHandler)
        {
            await _dBRoot.StartFightWithBot(id_mode, token);

            callbackHandler.Complete();
        }

        private void SwitchPrefab(RootPrefab activatingRootPrefab, CancellationToken token, CallbackHandler callbackHandler = null)
        {
            CheckThis();

            SwitchingPrefab(activatingRootPrefab, token, callbackHandler).Forget();
        }

        private async UniTask SwitchingPrefab(RootPrefab activatingRootPrefab, CancellationToken token, CallbackHandler dbRootCallbackHandler)
        {
            if (_currentRootPrefab != null)
            {
                _switchRootPrefabPanel.Show(new CancellationTokenData(token));
                await UniTask.WaitUntil(() => _switchRootPrefabPanel.IsComplete, cancellationToken: token);

                _currentRootPrefab.Deactivate();
                GC.Collect();
            }

            _currentRootPrefab = activatingRootPrefab;

            if (dbRootCallbackHandler != null)
                if (dbRootCallbackHandler.IsComplete == false)
                    await UniTask.WaitUntil(() => dbRootCallbackHandler.IsComplete, cancellationToken: token);

            _currentRootPrefab.Activate();

            await UniTask.WaitUntil(() => _currentRootPrefab.IsComplete, cancellationToken: token);
            await UniTask.WaitForSeconds(0.5f, cancellationToken: token);

            _switchRootPrefabPanel.Hide(new CancellationTokenData(token));

            await UniTask.WaitUntil(() => _switchRootPrefabPanel.IsComplete, cancellationToken: token);

            _currentRootPrefab.ActivateInputSystem();
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(RootPrefabController))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineSwitchRootPrefabPanel(),
                DefineStartMenuRootPrefab(),
                DefineGameFieldRootPrefab()
            };

            return list;
        }

        [ContextMenu(nameof(DefineSwitchRootPrefabPanel))]
        private ComponentAttachInfo DefineSwitchRootPrefabPanel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _switchRootPrefabPanel, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineStartMenuRootPrefab))]
        private ComponentAttachInfo DefineStartMenuRootPrefab()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _startMenuRootPrefab, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineGameFieldRootPrefab))]
        private ComponentAttachInfo DefineGameFieldRootPrefab()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _gameFieldRootPrefab, ComponentLocationTypes.InChildren);
        }
        #endregion
    }
}