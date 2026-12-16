using System.Collections.Generic;
using Tools.UI.ImageChangers;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Tools.UI
{
    //[RequireComponent(typeof(OnEnterColorChanger))]
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class SimpleButton : TowerAttackMonoBehaviour, IPointerClickHandler, IPointerExitHandler, IPointerUpHandler, IPointerEnterHandler, IPointerDownHandler, IAutomaticFillComponents
    {
        [SerializeField] protected CanvasGroup CanvasGroup;

        private IButtonImageChanger _imageChanger;
        private PointerDisableSettingsRoot _pointerDisableSettingsRoot; // readonly // Нечего его тут создавать, в Unity создается постоянно из-за сцены

        public bool IsClicked { get; protected set; }
        public bool IsTurnOff { get { CheckThis(); return CanvasGroup.blocksRaycasts == false; } }
        public bool IsDisable { get; private set; }
        public bool? IsActive { get; protected set; } = null;

        public PointerDisableSettingsRoot PointerDisableSettingsRoot { get { CheckThis(); return _pointerDisableSettingsRoot; } }

        public abstract void Init();

        protected void Init(IButtonImageChanger imageChanger)
        {
            StartInit();

            _pointerDisableSettingsRoot = new PointerDisableSettingsRoot(this.gameObject);
            _imageChanger = imageChanger;
        }

        protected override void OnBeforeDestroy()
        {
            _pointerDisableSettingsRoot.Dispose();

            CanvasGroup = null;
            _imageChanger = null;
            _pointerDisableSettingsRoot = null;

            base.OnBeforeDestroy();
        }

        protected void BaseActivate()
        {
            if (IsActive == true)
                return;

            IsActive = true;
            IsClicked = false;

            if (IsDisable)
            {
                SetDisableView();
                return;
            }

            _imageChanger.OnActivate();
            CanvasGroup.blocksRaycasts = true;
        }

        protected void BaseDeactivate()
        {
            if (IsActive == false)
                return;

            IsActive = false;

            CanvasGroup.blocksRaycasts = false;
        }

        public abstract void OnPointerClick(PointerEventData eventData);
        protected abstract void OnEnterClick();
        protected abstract void OnEnter();
        protected abstract void OnExit();

        public void OnPointerExit(PointerEventData eventData)
        {
            CheckThis();

            if (IsTurnOff)
                return;

            if (_pointerDisableSettingsRoot.OnPointerExit.IsDisable)
                return;

            _imageChanger.OnPointerExit();

            OnExit();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            CheckThis();

            if (IsTurnOff)
                return;

            _imageChanger.OnPointerUp();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            CheckThis();

            if (IsTurnOff)
                return;

            _imageChanger.OnPointerEnter();

            OnEnter();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            CheckThis();

            if (IsTurnOff)
                return;

            _imageChanger.OnPointerDown();
        }

        public void SetDisableView()
        {
            CheckThis();

            CanvasGroup.blocksRaycasts = false;
            _imageChanger.OnDisabled();
            IsDisable = true;
        }

        public void SetUndisableView()
        {
            CheckThis();

            CanvasGroup.blocksRaycasts = true;
            _imageChanger.OnActivate();
            IsDisable = false;
        }

        public virtual bool CanBeClicked()
        {
            CheckThis();

            return IsTurnOff == false;
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(SimpleButton))]
        public virtual List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineCanvasGroup()
            };

            return list;
        }

        [ContextMenu(nameof(DefineCanvasGroup))]
        private ComponentAttachInfo DefineCanvasGroup()
        {
            return AutomaticFillComponents.DefineComponent(this, ref CanvasGroup, ComponentLocationTypes.InThis);
        }
        #endregion 
    }
}