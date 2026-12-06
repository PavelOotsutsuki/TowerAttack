using System.Collections.Generic;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace Tools.UI
{
    [RequireComponent(typeof(FadablePanel))]
    public abstract class FadableConfirmableButton : ConfirmableButton, ICompletable//, IWorkable<CancellationTokenData, CancellationTokenData>
    {
        [SerializeField] private FadablePanel _fadablePanel;

        public bool IsComplete
        {
            get
            {
                CheckThis();

                return _fadablePanel.IsComplete;
            }
        }

        protected override void OnBeforeDestroy()
        {
            _fadablePanel = null;

            base.OnBeforeDestroy();
        }

        public override void Init()
        {
            base.Init();

            _fadablePanel.Init();
        }

        protected void BaseActivate2(CancellationTokenData tokenData)
        {
            base.BaseActivate();

            _fadablePanel.Show(tokenData);
        }

        protected void BaseDeactivate2(CancellationTokenData tokenData)
        {
            base.BaseDeactivate();

            _fadablePanel.Hide(tokenData);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(FadableConfirmableButton))]
        public override List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineFadablePanel()
            };

            list.AddRange(base.DefineAllComponents());

            return list;
        }

        [ContextMenu(nameof(DefineFadablePanel))]
        private ComponentAttachInfo DefineFadablePanel()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _fadablePanel, ComponentLocationTypes.InThis);
        }
        #endregion 
    }
}