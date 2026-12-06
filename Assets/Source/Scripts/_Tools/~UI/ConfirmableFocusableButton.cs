using System;
using System.Collections.Generic;
using Tools.Utils.FillComponents;
using Tools.Utils.Movements;
using UnityEngine;

namespace Tools.UI
{
    public class ConfirmableFocusableButton : ConfirmableButton, IWorkable
    {
        [SerializeField] private Transform _transform;
        [SerializeField] private float _scaleFactor = 1.2f;
        [SerializeField] private float _focusInDuration = 1f;
        [SerializeField] private float _focusOutDuration = 0.5f;

        private Vector3 _defaultScale;
        private IFocusCustomButtonWatcher _focusWatcher;
        private Movement _movement;
        private ReadOnlyTransform _ROTransform;
        private Action _onEnterClick;
        //private CancellationToken _menuParentToken;

        public virtual void Init(IFocusCustomButtonWatcher focusWatcher, Action onEnterClick)
        {
            _focusWatcher = focusWatcher;
            _onEnterClick = onEnterClick;
            //_menuParentToken = menuParentToken;

            _movement = new Movement(_transform);
            _ROTransform = new ReadOnlyTransform(_transform);
            _defaultScale = _ROTransform.GetLocalScale();

            base.Init();
        }

        protected override void OnBeforeDestroy()
        {
            _movement.Dispose();
            _ROTransform.Dispose();

            _transform = null;
            _focusWatcher = null;
            _movement = null;
            _ROTransform = null;
            _onEnterClick = null;

            base.OnBeforeDestroy();
        }

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            base.BaseActivate();
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            base.BaseDeactivate();
        }

        protected override void OnEnterClick()
        {
            _onEnterClick?.Invoke();
        }

        protected override void OnEnter()
        {
            base.OnEnter();

            OnFocus();
        }

        protected override void OnExit()
        {
            base.OnExit();

            OnUnfocus();
        }

        private void OnFocus()
        {
            _focusWatcher.SetFocused(this);
            _movement.Stop();
            _movement.MoveLocalSmoothly(_ROTransform.GetLocalPosition(), _ROTransform.GetRotationVector(), _focusInDuration, _defaultScale * _scaleFactor);
        }

        private void OnUnfocus()
        {
            _movement.Stop();
            _movement.MoveLocalSmoothly(_ROTransform.GetLocalPosition(), _ROTransform.GetRotationVector(), _focusOutDuration, _defaultScale);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(ConfirmableFocusableButton))]
        public override List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineTransform()
            };

            list.AddRange(base.DefineAllComponents());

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