using System.Collections.Generic;
using Tools.UI;
using UnityEngine.EventSystems;

namespace Menues
{
    public abstract class CustomFocusMenuButtonsPanel : MenuButtonsPanel, IFocusCustomButtonWatcher//, IAutomaticFillComponents
    {
        private ISelectHandler _selectHandler;
        private IEnumerable<ConfirmableFocusableButton> _focusableButtons;

        protected void Init(ISelectHandler selectHandler, IEnumerable<ConfirmableFocusableButton> focusableButtons)
        {
            StartInit();

            _selectHandler = selectHandler;
            _focusableButtons = focusableButtons;
        }

        protected override void OnBeforeDestroy()
        {
            _selectHandler = null;
            _focusableButtons = null;

            base.OnBeforeDestroy();
        }

        public override void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            base.Activate();

            foreach (ConfirmableFocusableButton focusableButton in _focusableButtons)
            {
                focusableButton.Activate();
            }

            EventSystem.current.SetSelectedGameObject(null);
            _selectHandler.Activate();
        }

        public override void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            base.Deactivate();

            foreach (ConfirmableFocusableButton focusableButton in _focusableButtons)
            {
                focusableButton.Deactivate();
            }
        }

        public override void OnEnterPress()
        {
            CheckThis();

            _selectHandler.OnEnterPress();
        }

        public override void OnDownArrow()
        {
            CheckThis();

            _selectHandler.OnDownArrow();
        }

        public override void OnUpArrow()
        {
            CheckThis();

            _selectHandler.OnUpArrow();
        }

        public override void OnLeftArrow()
        {
            CheckThis();

            _selectHandler.OnLeftArrow();
        }

        public override void OnRightArrow()
        {
            CheckThis();

            _selectHandler.OnRightArrow();
        }

        public void SetFocused(ConfirmableFocusableButton focusedButton)
        {
            CheckThis();

            _selectHandler.SetFocused(focusedButton);
        }
    }
}