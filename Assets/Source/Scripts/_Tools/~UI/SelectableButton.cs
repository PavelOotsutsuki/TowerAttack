using Tools.UI.ImageChangers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tools.UI
{
    public abstract class SelectableButton : SimpleButton
    {
        [SerializeField] private MonoBehaviour _ISelectableButtonImageChanger;

        private ISelectableButtonImageChanger _imageChanger;

        public override void Init()
        {
            try
            {
                _imageChanger = (ISelectableButtonImageChanger)_ISelectableButtonImageChanger;
            }
            catch
            {
                _imageChanger = GetComponent<ISelectableButtonImageChanger>();
            }

            base.Init(_imageChanger);
        }

        protected override void OnBeforeDestroy()
        {
            _ISelectableButtonImageChanger = null;
            _imageChanger = null;

            base.OnBeforeDestroy();
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            CheckThis();

            if (eventData != null) // Если null, значит насильно вызвали, значит надо
            {
                if (CanBeClicked() == false)
                    return;
            }

            if (IsClicked == false)
            {
                OnEnterClick();
            }
            else
            {
                OnExitClick();
            }

            IsClicked = IsClicked == false;
            _imageChanger.OnPointerClick();
        }

        protected override void OnEnter()
        { }

        protected override void OnExit()
        { }

        protected override void OnEnterClick()
        {
            _imageChanger.OnEnterClick();
        }

        protected virtual void OnExitClick()
        {
            _imageChanger.OnExitClick();
        }
    }
}