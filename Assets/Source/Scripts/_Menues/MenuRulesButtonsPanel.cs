using System;
using System.Collections.Generic;
using Cards.Views;
using Cards.Views.BigCardViews.Capabilities;
using TMPro;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.UI;

namespace Menues
{
    public class MenuRulesButtonsPanel : MenuButtonsPanel, IAutomaticFillComponents
    {
        private const string DefaultRules = "У каждого игрока есть Замок, в который игрок кладет выбранную карту в начале боя. Ваша цель" +
            " – угадать номер карты противника. Всего 50 карт, по 1 копии каждой, колода общая.\n";

        [SerializeField] private GoBackOnMainPanelButton _goBackOnMainPanelButton;
        [SerializeField] private TMP_Text _label;
        [SerializeField] private ScrollRect _scrollRect;

        public void Init(Action onClickGoBackOnMainPanelButton, CardCapabilityDescription cardCapabilityDescription)
        {
            StartInit();

            _goBackOnMainPanelButton.Init(onClickGoBackOnMainPanelButton);

            _label.text = $"{DefaultRules}\n{cardCapabilityDescription.GetAllCapabilitiesDescription((CardCapability)(-1))}";
        }

        protected override void OnBeforeDestroy()
        {
            _goBackOnMainPanelButton = null;
            _label = null;
            _scrollRect = null;

            base.OnBeforeDestroy();
        }

        public override void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            base.Activate();

            float height = _label.preferredHeight;

            RectTransform content = _scrollRect.content;
            RectTransform scrollRect = _scrollRect.transform as RectTransform; // Хуйня, но вроде и серилизовать её тоже хуйня

            content.sizeDelta = new Vector2(content.offsetMax.x * (-1f), height);
            content.anchoredPosition = new Vector2(content.anchoredPosition.x, scrollRect.rect.height);
            _scrollRect.verticalScrollbar.Select();
        }

        public override void OnDownArrow()
        { CheckThis(); }

        public override void OnEnterPress()
        { CheckThis(); }

        public override void OnUpArrow()
        { CheckThis(); }

        public override void OnLeftArrow()
        { CheckThis(); }

        public override void OnRightArrow()
        { CheckThis(); }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(MenuRulesButtonsPanel))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineGoBackOnMainPanelButton(),
                //DefineTMP_Text(),
                DefineScrollRect()
            };

            return list;
        }

        [ContextMenu(nameof(DefineGoBackOnMainPanelButton))]
        private ComponentAttachInfo DefineGoBackOnMainPanelButton()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _goBackOnMainPanelButton, ComponentLocationTypes.InChildren);
        }

        //[ContextMenu(nameof(DefineTMP_Text))]
        //private ComponentAttachInfo DefineTMP_Text()
        //{
        //    return AutomaticFillComponents.DefineComponent(this, ref _label, ComponentLocationTypes.InChildren);
        //}

        [ContextMenu(nameof(DefineScrollRect))]
        private ComponentAttachInfo DefineScrollRect()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _scrollRect, ComponentLocationTypes.InChildren);
        }
        #endregion
    }
}