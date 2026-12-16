using System;
using System.Collections.Generic;
using Tools;
using Tools.Utils.FillComponents;
using Tools.Utils.Movements;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Tools.Utils;
using Tools.Settings;

namespace Menues
{
    public class GoBackOnMainPanelButton : Button, IAutomaticFillComponents
    {
        [SerializeField] private Transform _transform;
        [SerializeField] private float _scaleFactor = 1.2f;
        [SerializeField] private float _focusInDuration = 1f;
        [SerializeField] private float _focusOutDuration = 0.5f;

        private Vector3 _defaultScale;
        private Movement _movement;
        private ReadOnlyTransform _ROTransform;
        private Action _onEnterClick;

        private bool _isInit = false;
        private bool _isDestroyed = false;

        private string _ownerPath= null;

        public void Init(Action onEnterClick)
        {
            StartInit();

            _onEnterClick = onEnterClick;

            _movement = new Movement(_transform);
            _ROTransform = new ReadOnlyTransform(_transform);
            _defaultScale = _ROTransform.GetLocalScale();
        }

        protected virtual void OnBeforeDestroy()
        {
            _movement.Dispose();
            _ROTransform.Dispose();

            _transform = null;
            _movement = null;
            _ROTransform = null;
            _onEnterClick = null;
        }

        public override void OnSubmit(BaseEventData eventData)
        {
            CheckThis();

            base.OnSubmit(eventData);

            OnClick();
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            CheckThis();

            base.OnPointerClick(eventData);

            OnClick();
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            CheckThis();

            base.OnPointerEnter(eventData);

            OnEnter();
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            CheckThis();

            base.OnPointerExit(eventData);

            OnExit();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            CheckThis();

            base.OnSelect(eventData);

            OnEnter();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            CheckThis();

            base.OnDeselect(eventData);

            OnExit();
        }

        private void OnClick()
        {
            OnExit();
            _onEnterClick?.Invoke();
        }

        private void OnEnter()
        {
            _movement.Stop();
            _movement.MoveLocalSmoothly(_ROTransform.GetLocalPosition(), _ROTransform.GetRotationVector(), _focusInDuration, _defaultScale * _scaleFactor);
        }

        private void OnExit()
        {
            _movement.Stop();
            _movement.MoveLocalSmoothly(_ROTransform.GetLocalPosition(), _ROTransform.GetRotationVector(), _focusOutDuration, _defaultScale);
        }

        protected void StartInit()
        {
            // #if UNITY_EDITOR
            Utils.StartInit_Monobeh(ref _isInit, GetType().Name, this.gameObject, OnDestroy, ref _ownerPath);
            // #endif
        }

        protected void CheckThis()
        {
#if UNITY_EDITOR
            CheckThisIsInit();
            CheckThisIsAlive();
#endif
        }

        protected void CheckThisIsInit()
        {
#if UNITY_EDITOR
            Utils.CheckThisIsInit_Monobeh(_isInit, GetType().Name);
#endif
        }

        protected void CheckThisIsAlive()
        {
#if UNITY_EDITOR
            Utils.CheckThisIsAlive_Monobeh(this, GetType().Name);
#endif
        }

        protected override void OnDestroy()
        {
            if (_isDestroyed)
                return;

            _isDestroyed = true;
            OnBeforeDestroy();

            base.OnDestroy();

#if UNITY_EDITOR
            Utils.CheckObjectOnExists(this, GetType().Name, _ownerPath, Convert.ToInt32(GameSettings.DelayForCheckObjectOnExists));
#endif
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(GoBackOnMainPanelButton))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineTransform()
            };

            return list;
        }

        [ContextMenu(nameof(DefineTransform))]
        private ComponentAttachInfo DefineTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _transform, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}