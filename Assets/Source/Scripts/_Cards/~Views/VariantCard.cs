using System;
using System.Collections.Generic;
using Cards.Effects;
using Tools;
using Tools.Settings;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace Cards.Views
{
    public class VariantCard : TowerAttackMonoBehaviour, IDiscoverable, IAutomaticFillComponents
    {
        [SerializeField] private VariantCardConfig _config;
        [SerializeField] private RectTransform _rectTransform;

        private Guid _variantCardGlobalGuid;
        private CardViewData _viewData;

        public ReadOnlyRectTransform RORTransform { get; private set; }
        public CardViewData ViewData { get { CheckThis(); return _viewData; } }
        public CardEffectConfig EffectConfig { get { CheckThis(); return _config.Effect; } }
        public string LogID { get { CheckThis(); return _variantCardGlobalGuid.ToString(); } }

        public void Init(Guid? variantCardGlobalGuid = null)
        {
            StartInit();

            _variantCardGlobalGuid = variantCardGlobalGuid ?? Guid.NewGuid();

            RORTransform = new ReadOnlyRectTransform(_rectTransform);
            RORTransform.SetSize(GameSettings.CardSize);

            _viewData = new CardViewData(_config.CardViewConfig, _config.CardCapability);
        }

        protected override void OnBeforeDestroy()
        {
            RORTransform.Dispose();

            _config = null;
            _rectTransform = null;
            _viewData = null;
            RORTransform = null;

            base.OnBeforeDestroy();
        }

        public void Kill()
        {
            CheckThis();

            Destroy(gameObject);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(VariantCard))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineRectTransform(),
            };

            return list;
        }

        [ContextMenu(nameof(DefineRectTransform))]
        private ComponentAttachInfo DefineRectTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _rectTransform, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}