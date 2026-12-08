using UnityEngine;
using Tools;
using Tools.Utils.FillComponents;
using System.Collections.Generic;
using Tools.Utils.Screens;
using Cards.Views.BigCardViews.Capabilities;
using System;

namespace Cards.Views.BigCardViews.BigCards
{
    public class BigCard : TowerAttackMonoBehaviour, IViewable<BigCardShowData>, IAutomaticFillComponents
    {
        [SerializeField, Min(1f)] private float _scaleFactor = 2f;

        [SerializeField] private CardView _cardView;
        [SerializeField] private RectTransform _rectTransform;

        private float _bigHeight;
        private float _bigWidth;
        private float _sizeFactor;
        private float _canvasHeight;
        private float _screenFactorHeight;
        private float _screenFactorWidth;

        public bool? IsShown { get; private set; } = false;

        internal void Init(CardCapabilityDescription cardCapabilityDescription)
        {
            StartInit();

            _rectTransform.rotation = Quaternion.identity;
            _canvasHeight = ScreenView.Y();
            _cardView.Init(cardCapabilityDescription);

            Hide();
        }

        protected override void OnBeforeDestroy()
        {
            _cardView.Dispose();

            _cardView = null;
            _rectTransform = null;

            base.OnBeforeDestroy();
        }

        public void Hide()
        {
            CheckThis();

            if (IsShown == false)
                return;

            IsShown = false;

            gameObject.SetActive(false);
        }

        public void Show(BigCardShowData data)
        {
            CheckThis();

            if (IsShown == true)
                return;

            IsShown = true;

            _cardView.FillData(data.CardViewData);

            _sizeFactor = data.CardSize.x / data.CardSize.y;
            _bigHeight = _canvasHeight / _scaleFactor;
            _bigWidth = _bigHeight * _sizeFactor;

            _rectTransform.sizeDelta = new Vector2(_bigWidth, _bigHeight);

            switch (data.PositionType)
            {
                case BigCardPositionType.RightUp:
                    ShowOnRightUp();
                    break;
                case BigCardPositionType.InsteadOfTarget:
                    ShowOnInsteadOfTarget(data.PositionX);
                    break;
                case BigCardPositionType.LeftOfTarget:
                    ShowOnLeftOfTarget(data);
                    break;
                default:
                    throw new NotImplementedException($"Неизвестный {nameof(BigCardPositionType)}: {data.PositionType}");
            }

            #region DEBUG
            //Debug.Log("data.CardSize.x: " + data.CardSize.x); // 150
            //Debug.Log("data.CardSize.y: " + data.CardSize.y); // 210
            //Debug.Log("_canvasHeight: " + _canvasHeight);     // 1080
            //Debug.Log("_scaleFactor: " + _scaleFactor);       // 1.5
            //Debug.Log("_bigHeight: " + _bigHeight);           // 720
            //Debug.Log("_bigWidth: " + _bigWidth);             // 514.2857
            //Debug.Log("Screen.height: " + Screen.height);     // 2160
            //Debug.Log("_screenFactor: " + _screenFactor);     // 2
            //Debug.Log("_rectTransform.position: " + _rectTransform.position); // (720.00, 1560.00, 0.00)
            #endregion

            gameObject.SetActive(true);
        }

        private void ShowOnRightUp()
        {
            _rectTransform.anchorMin = new Vector2(1f, 1f);
            _rectTransform.anchorMax = new Vector2(1f, 1f);

            _rectTransform.pivot = new Vector2(1f, 1f);
            _rectTransform.anchoredPosition = Vector2.zero;

            //_rectTransform.localPosition = new Vector2(ScreenView.X() / 2f - _bigWidth / 2f, ScreenView.Y() / 2f - _bigHeight / 2f);
        }

        private void ShowOnInsteadOfTarget(float positionX)
        {
            _rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            _rectTransform.anchorMax = new Vector2(0.5f, 0.5f);

            _rectTransform.pivot = new Vector2(0.5f, 0.5f);

            _screenFactorHeight = Screen.height / _canvasHeight;
            //_screenFactorWidth = Screen.width / ScreenView.X();

            _rectTransform.position = new Vector2(positionX, (_bigHeight / 2f + _canvasHeight / 10f) * _screenFactorHeight);
        }

        private void ShowOnLeftOfTarget(BigCardShowData data)
        {
            _rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            _rectTransform.anchorMax = new Vector2(0.5f, 0.5f);

            _rectTransform.pivot = new Vector2(0.5f, 0.5f);

            Vector2 targetPosition = data.LocalPosition;
            float width = data.Width;
            //Debug.Log($"targetPosition: {targetPosition}");
            //Debug.Log($"width: {width}");
            //Debug.Log($"data.CardSize.x: {data.CardSize.x}");
            //Debug.Log($"new Vector2(targetPosition.x - width / 2f - data.CardSize.x / 2f - 40f, targetPosition.y);: {new Vector2(targetPosition.x - width / 2f - data.CardSize.x / 2f + 32f, targetPosition.y)}");

            //_sizeFactor = data.CardSize.x / data.CardSize.y;
            //_bigHeight = _canvasHeight / _scaleFactor;
            //_bigWidth = _bigHeight * _sizeFactor;

            _rectTransform.localPosition = new Vector2(targetPosition.x - width / 2f - _bigWidth / 2f + 32f, targetPosition.y);
            //Debug.Log($" _rectTransform.localPosition: {_rectTransform.localPosition}");


            //float positionX = data.PositionX;
            //float positionY = data.PositionY;

            //Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(Camera.current, new Vector2(positionX, positionY));

            //Vector2 localPoint = RectTransformUtility.ScreenPointToLocalPointInRectangle(parent)


            //_screenFactorWidth = Screen.width / ScreenView.X();

            //_rectTransform.sizeDelta = new Vector2(_bigWidth, _bigHeight);

            //_rectTransform.position = new Vector2((positionX - width - (_bigWidth /2f)), positionY);



        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(BigCard))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineRectTransform()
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