using System.Collections.Generic;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace Tools.UI
{
    [RequireComponent(typeof(Label))]
    [RequireComponent(typeof(NascentPanel))]
    public class NascentLabel : TowerAttackMonoBehaviour, IViewable<CancellationTokenData>, IShowable<LabelActivateDataAsync>, IAutomaticFillComponents
    {
        [SerializeField] private Label _label;
        [SerializeField] private NascentPanel _nascentPanel;

        public bool IsComplete { get { CheckThis(); return _nascentPanel.IsComplete; } }
        public bool? IsShown { get { CheckThis(); return _nascentPanel.IsActive; } }

        public void Init()
        {
            StartInit();

            _label.Init();
            _nascentPanel.Init();
        }

        protected override void OnBeforeDestroy()
        {
            _label = null;
            _nascentPanel = null;

            base.OnBeforeDestroy();
        }

        public void Show(LabelActivateDataAsync data)
        {
            CheckThis();

            _label.SetText(data.Message);
            _nascentPanel.Activate(data);
        }

        public void Show(CancellationTokenData tokenData)
        {
            CheckThis();

            _nascentPanel.Activate(tokenData);
        }

        public void Hide()
        {
            CheckThis();

            _nascentPanel.Deactivate();
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(NascentLabel))]
        public virtual List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineLabel(),
                DefineNascentPanel()
            };

            return list;
        }

        [ContextMenu(nameof(DefineLabel))]
        private ComponentAttachInfo DefineLabel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _label, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineNascentPanel))]
        private ComponentAttachInfo DefineNascentPanel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _nascentPanel, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}