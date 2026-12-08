using System;
using Cards.Views.BigCardViews;
using Cards.Views.BigCardViews.BigCards;
using Tools;
using UnityEngine.EventSystems;

namespace Cards.Views
{
    public class CardFeatureHelper : TowerAttackMonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private bool _isActive;

        private CardViewService _cardViewService;
        private Func<BigCardShowData> _bigCardShowDataGetter;
        private Func<bool> _isDelayTimeAfterActivateIsOverCallback;

        private bool _isFirstTryActivate;

        internal void Init(CardViewService cardViewService, Func<BigCardShowData> bigCardShowDataGetter,
            Func<bool> isDelayTimeAfterActivateIsOverCallback)
        {
            StartInit();

            _cardViewService = cardViewService;
            _bigCardShowDataGetter = bigCardShowDataGetter;
            _isDelayTimeAfterActivateIsOverCallback = isDelayTimeAfterActivateIsOverCallback;
            _isActive = false;
            _isFirstTryActivate = true;
        }

        protected override void OnBeforeDestroy()
        {
            _cardViewService = null;
            _bigCardShowDataGetter = null;
            _isDelayTimeAfterActivateIsOverCallback = null;

            base.OnBeforeDestroy();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            CheckThis();

            if (_isDelayTimeAfterActivateIsOverCallback.Invoke() == false && _isFirstTryActivate == true)
            {
                _isFirstTryActivate = false;
                return;
            }

            BigCardShowData bigCardShowData = _bigCardShowDataGetter.Invoke();
            BigCardRootActivateData bigCardRootActivateData = new BigCardRootActivateData(bigCardShowData);

            _cardViewService.SetOverview(null, bigCardRootActivateData, null);

            _isActive = true;
            _isFirstTryActivate = false;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            CheckThis();

            if (_isActive == false)
                return;

            _cardViewService.SetDefaultView();
            _isActive = false;
            _isFirstTryActivate = true;
        }
    }
}