using System.Collections.Generic;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace Tools.UI
{
    [RequireComponent(typeof(FadablePanel))]
    [RequireComponent(typeof(Label))]
    public class FadableLabel : TowerAttackMonoBehaviour, ICompletable, IViewable<CancellationTokenData, CancellationTokenData>, IShowable<LabelActivateDataAsync>, IAutomaticFillComponents
    {
        [SerializeField] private Label _label;
        [SerializeField] private FadablePanel _fadablePanel;

        public bool IsComplete
        {
            get
            {
                CheckThis();

                return _fadablePanel.IsComplete;
            }
        }
        public bool? IsShown { get { CheckThis(); return _fadablePanel.IsShown; } }

        //public int TextLength => _label.TextLength;

        public virtual void Init()
        {
            StartInit();

            _label.Init();
            _fadablePanel.Init();
        }

        protected override void OnBeforeDestroy()
        {
            _label = null;
            _fadablePanel = null;
            
            base.OnBeforeDestroy();
        }
        public void SetText(string text)
        {
            CheckThis();

            _label.SetText(text);
        }

        public void Show(LabelActivateDataAsync data)
        {
            CheckThis();

            _label.SetText(data.Message);

            Show((CancellationTokenData)data);
        }

        public void Show(CancellationTokenData tokenData)
        {
            CheckThis();

            _fadablePanel.Show(tokenData);
        }

        public virtual void Hide(CancellationTokenData tokenData)
        {
            CheckThis();

            _fadablePanel.Hide(tokenData);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(FadableLabel))]
        public virtual List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineLabel(),
                DefineFadablePanel()
            };

            return list;
        }

        [ContextMenu(nameof(DefineLabel))]
        private ComponentAttachInfo DefineLabel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _label, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineFadablePanel))]
        private ComponentAttachInfo DefineFadablePanel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _fadablePanel, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}