using System.Collections.Generic;
using System.Threading;
using Tools;
using Tools.UI;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace GameFields.LightControls
{
    [RequireComponent(typeof(FadablePanel))]
    public class LightPanel : TowerAttackMonoBehaviour, IViewable, IAutomaticFillComponents//FadablePanel
    {
        [SerializeField] private FadablePanel _fadablePanel;
        [SerializeField] private Transform _transform;

        private CancellationToken _fightToken;

        public bool? IsShown { get; private set; } = null;

        public void Init(CancellationToken fightToken)
        {
            StartInit();

            _fightToken = fightToken;

            gameObject.SetActive(true);
            _fadablePanel.Init();
        }

        protected override void OnBeforeDestroy()
        {
            _fadablePanel = null;
            _transform = null;

            base.OnBeforeDestroy();
        }

        public void Show()
        {
            CheckThis();

            if (IsShown == true)
                return;

            IsShown = true;

            _fadablePanel.Show(new CancellationTokenData(_fightToken));
            _transform.SetAsFirstSibling();
        }

        public void Hide()
        {
            CheckThis();

            if (IsShown == false)
                return;

            IsShown = false;
            _fadablePanel.Hide(new CancellationTokenData(_fightToken));
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(LightPanel))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineFadablePanel(),
                DefineTransform()
            };

            return list;
        }

        [ContextMenu(nameof(DefineFadablePanel))]
        private ComponentAttachInfo DefineFadablePanel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _fadablePanel, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineTransform))]
        private ComponentAttachInfo DefineTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _transform, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}