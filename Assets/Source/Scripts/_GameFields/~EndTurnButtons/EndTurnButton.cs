using System.Collections.Generic;
using System.Threading;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.UI;

namespace GameFields.EndTurnButtons
{
    public class EndTurnButton : TowerAttackMonoBehaviour, IWorkable, IEndTurnButtonStateWatcher, IAutomaticFillComponents
    {
        [SerializeField] private ChangeSideAnimatorData _data;
        [SerializeField] private Button _button;

        private ChangeSideAnimator _changeSideAnimator;

        public bool EndTurnClicked { get { CheckThis(); return _changeSideAnimator.IsActiveSide; } }
        public bool? IsActive { get; private set; } = null;

        public void Init(CancellationToken fightToken)
        {
            StartInit();

            _changeSideAnimator = new ChangeSideAnimator(_data, _button, fightToken);

            //Deactivate();
        }

        protected override void OnBeforeDestroy()
        {
            _button.onClick.RemoveListener(OnClick);
            _changeSideAnimator.Dispose();

            _data = null;
            _button = null;
            _changeSideAnimator = null;

            base.OnBeforeDestroy();
        }

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            _changeSideAnimator.PlayUnlockButtonAnimation();
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            _changeSideAnimator.PlayLockButtonAnimation();
        }

        private void OnClick()
        {
            CheckThis();

            Deactivate();
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnClick);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(EndTurnButton))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineButton()
            };

            return list;
        }

        [ContextMenu(nameof(DefineButton))]
        private ComponentAttachInfo DefineButton()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _button, ComponentLocationTypes.InThisElseChildren);
        }
        #endregion
    }
}