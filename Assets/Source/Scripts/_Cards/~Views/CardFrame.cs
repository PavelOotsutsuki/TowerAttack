using System.Collections.Generic;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.UI;

namespace Cards.Views
{
    [RequireComponent(typeof(CanvasGroup))]
    internal class CardFrame : TowerAttackMonoBehaviour, IViewable, IAutomaticFillComponents
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Image _frameImage;
        [SerializeField] private Color _defaultColor;
        [SerializeField] private Color _enableFrameColor;
        [SerializeField] private Color _disableFrameColor;

        public bool? IsShown { get; private set; } = null;

        public void Init()
        {
            StartInit();

            _frameImage.color = _defaultColor;
        }

        protected override void OnBeforeDestroy()
        {
            _canvasGroup = null;
            _frameImage = null;

            base.OnBeforeDestroy();
        }

        public void Block()
        {
            CheckThis();

            _frameImage.color = _disableFrameColor;

            _canvasGroup.blocksRaycasts = false;
        }

        public void Unblock()
        {
            CheckThis();

            _frameImage.color = _enableFrameColor;

            _canvasGroup.blocksRaycasts = true;
        }

        public void Neutral()
        {
            CheckThis();

            _frameImage.color = _defaultColor;

            _canvasGroup.blocksRaycasts = false;
        }

        public void Show()
        {
            CheckThis();

            if (IsShown == true)
                return;

            IsShown = true;

            _canvasGroup.alpha = 1;
        }

        public void Hide()
        {
            CheckThis();

            if (IsShown == false)
                return;

            IsShown = false;

            _canvasGroup.alpha = 0;
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(CardFrame))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineCanvasGroup(),
                DefineImage()
            };

            return list;
        }

        [ContextMenu(nameof(DefineCanvasGroup))]
        private ComponentAttachInfo DefineCanvasGroup()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _canvasGroup, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineImage))]
        private ComponentAttachInfo DefineImage()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _frameImage, ComponentLocationTypes.InThis);
        }
        #endregion 
    }
}