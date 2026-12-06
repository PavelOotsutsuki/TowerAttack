using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Tools;
using Tools.InputSettings;
using Tools.Utils;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace Menues
{
    public abstract class Menu : TowerAttackMonoBehaviour, IWorkable, ICompletable, IMenuInputActivateWatcher, IAutomaticFillComponents
    {
        [SerializeField] private MenuLabel _fightMenuLabel;
        [SerializeField] private MenuPanel _fightMenuPanel;
        [SerializeField] private CanvasGroup _canvasGroup;

        protected MenuButtonsPanelRoot MenuButtonsPanelRoot;
        protected CancellationToken MenuParentToken;

        private CancellationTokenSource _currentCTS;

        public bool? IsActive { get; private set; } = null;
        public bool IsComplete { get; protected set; }

        public IFocusedButtonEnterHandler CurrentMenuButtonInputHandler { get { CheckThis(); return MenuButtonsPanelRoot.CurrentMenuButtonInputHandler; } }

        protected void Init(MenuButtonsPanelRoot menuButtonsPanelRoot, CancellationToken menuParentToken)
        {
            StartInit();

            gameObject.SetActive(false);
            IsComplete = true;
            IsActive = false;
            _canvasGroup.blocksRaycasts = true;

            MenuButtonsPanelRoot = menuButtonsPanelRoot;
            MenuParentToken = menuParentToken;

            _fightMenuLabel.Init();
            _fightMenuPanel.Init();
        }

        protected override void OnBeforeDestroy()
        {
            Utils.DestroyCTS(ref _currentCTS);

            _fightMenuLabel = null;
            _fightMenuPanel = null;
            _canvasGroup = null;
            MenuButtonsPanelRoot = null;

            base.OnBeforeDestroy();
        }
        public void Activate()
        {
            CheckThis();

            if (IsActive == true || IsComplete == false)
                return;

            OnActivateInput();

            IsComplete = false;
            IsActive = true;

            Utils.DestroyCTS(ref _currentCTS);
            _currentCTS = CancellationTokenSource.CreateLinkedTokenSource(MenuParentToken);

            gameObject.SetActive(true);

            Activating(_currentCTS.Token).Forget();
        }

        protected abstract void OnActivateInput();

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false || IsComplete == false)
                return;

            IsActive = false;
            IsComplete = false;

            Utils.DestroyCTS(ref _currentCTS);
            _currentCTS = CancellationTokenSource.CreateLinkedTokenSource(MenuParentToken);

            OnDeactivateInput();

            Deactivating(_currentCTS.Token).Forget();
        }

        protected abstract void OnDeactivateInput();

        private async UniTask Activating(CancellationToken token)
        {
            _fightMenuLabel.Show(new CancellationTokenData(token));
            _fightMenuPanel.Show(new CancellationTokenData(token));
            MenuButtonsPanelRoot.Activate();

            await UniTask.WaitUntil(() => _fightMenuLabel.IsComplete && _fightMenuPanel.IsComplete && MenuButtonsPanelRoot.IsComplete, cancellationToken: token);

            OnActivatingInput();

            IsComplete = true;
        }

        protected abstract void OnActivatingInput();

        private async UniTask Deactivating(CancellationToken token)
        {
            DeactivateChilds(token);

            await UniTask.WaitUntil(() => _fightMenuLabel.IsComplete && _fightMenuPanel.IsComplete && MenuButtonsPanelRoot.IsComplete, cancellationToken: token);

            gameObject.SetActive(false);
            OnDeactivatingInput();

            IsComplete = true;
        }

        private void DeactivateChilds(CancellationToken token)
        {
            _fightMenuLabel.Hide(new CancellationTokenData(token));
            _fightMenuPanel.Hide(new CancellationTokenData(token));
            MenuButtonsPanelRoot.Deactivate();
        }

        protected abstract void OnDeactivatingInput();

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(Menu))]
        public virtual List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineMenuLabel(),
                DefineMenuPanel(),
                DefineCanvasGroup()
            };

            return list;
        }

        [ContextMenu(nameof(DefineMenuLabel))]
        private ComponentAttachInfo DefineMenuLabel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _fightMenuLabel, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineMenuPanel))]
        private ComponentAttachInfo DefineMenuPanel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _fightMenuPanel, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DefineCanvasGroup))]
        private ComponentAttachInfo DefineCanvasGroup()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _canvasGroup, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}