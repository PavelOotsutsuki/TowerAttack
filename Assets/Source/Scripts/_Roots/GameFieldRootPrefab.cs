using System;
using System.Collections.Generic;
using Tools.Utils.FillComponents;
using UnityEngine;
using Zenject;
using Cysharp.Threading.Tasks;
using System.Threading;
using Tools.Loads;

namespace Roots
{
    public class GameFieldRootPrefab : RootPrefab, IAutomaticFillComponents
    {
        [SerializeField] private GameFieldRootContainer _gameFieldRootContainer;
        [Inject] private LoadRoot _loadRoot;

        private GameFieldRoot _currentGameFieldRoot;
        private Action _onDestroyPrefab;

        public void Init(DiContainer diContainer, Action onDestroyPrefab, CancellationToken gameRootToken)
        {
            _onDestroyPrefab = onDestroyPrefab;

            base.Init(diContainer, _gameFieldRootContainer, gameRootToken);
        }

        protected override void OnBeforeDestroy()
        {
            _gameFieldRootContainer = null;
            _loadRoot = null;
            _currentGameFieldRoot = null;
            _onDestroyPrefab = null;

            base.OnBeforeDestroy();
        }

        protected override void OnActivate()
        {
            _currentGameFieldRoot = CurrentGameObject.GetComponent<GameFieldRoot>();
            //Debug.Log("GameFieldRootPrefab: " + GameRootToken.GetHashCode());

            _currentGameFieldRoot.Init(_onDestroyPrefab);
            _currentGameFieldRoot.Activate();

            WaitingToComplete(GameRootToken).Forget();
        }

        protected override void OnDeactivate()
        {
            Destroy(CurrentGameObject);
            CurrentGameObject = null;
            _currentGameFieldRoot = null;
        }

        private async UniTask WaitingToComplete(CancellationToken token)
        {
            await UniTask.Delay(500, cancellationToken: token);

            if (_currentGameFieldRoot.IsInitComplete == false)
            {
                LoadSession loadSession = new LoadSession();
                _loadRoot.AddSession(loadSession);

                await UniTask.WaitUntil(() => _currentGameFieldRoot.IsInitComplete, cancellationToken: token);
                loadSession.Complete();
            }

            IsComplete = true;
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(GameFieldRootPrefab))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineGameFieldRootContainer()
            };

            return list;
        }

        [ContextMenu(nameof(DefineGameFieldRootContainer))]
        private ComponentAttachInfo DefineGameFieldRootContainer()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _gameFieldRootContainer, ComponentLocationTypes.InThisElseChildren);
        }
        #endregion
    }
}