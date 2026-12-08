using System.Collections.Generic;
using System.Threading;
using Cards.Views.BigCardViews;
using Cards.Views.BigCardViews.BigCards;
using Cards.Views.BigCardViews.Capabilities;
using Cards.Views.BigCardViews.CardDescriptions;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Cards.Views
{
    [RequireComponent(typeof(CanvasGroup))]
    internal class CardFront : TowerAttackMonoBehaviour, IFeatureWatcher, IPointerExitHandler, IPointerEnterHandler, IViewable, IAutomaticFillComponents
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        [SerializeField] private CardView _cardView;

        private ReadOnlyRectTransform _RORCardTransform;
        private CardViewService _cardViewService;
        private Vector2 _cardSize;
        private BigCardRootActivateData _bigCardRootActivateData;
        private CardFrame _cardFrame;
        private CancellationToken _cardToken;

        public bool IsBlock { get; private set; }
        public bool? IsShown { get; private set; } = null;

        public string Feature { get { CheckThis(); return _cardView.Feature; } }

        internal void Init(CardViewData cardViewData, ReadOnlyRectTransform RORCartTransform,
            CardViewService cardViewService, Vector2 cardSize, CardFrame cardFrame,
            CardCapabilityDescription cardCapabilityDescription, CancellationToken cardToken)
        {
            StartInit();

            _RORCardTransform = RORCartTransform;
            _cardViewService = cardViewService;
            _cardSize = cardSize;
            _cardView.Init(cardCapabilityDescription);
            _cardFrame = cardFrame;
            _cardToken = cardToken;

            IsBlock = false;

            DefineSmallSize();
            SetView(cardViewData);
        }

        protected override void OnBeforeDestroy()
        {
            _cardView.Dispose();

            _canvasGroup = null;
            _cardView = null;
            _RORCardTransform = null;
            _cardViewService = null;
            _bigCardRootActivateData = null;
            _cardFrame = null;

            base.OnBeforeDestroy();
        }

        private void OnDisable()
        {
            if (_cardViewService.IsView(this))
                EndReview();
        }

        public void SetView(CardViewData cardViewData)
        {
            CheckThis();

            _cardView.FillData(cardViewData);

            BigCardShowData bigCardShowData = new BigCardShowData(_cardSize, _RORCardTransform, cardViewData, BigCardPositionType.InsteadOfTarget);
            CardDescriptionActivateData cardDescriptionActivateData = new CardDescriptionActivateData(cardViewData.Description, _cardToken);
            CapabilityDescriptionActivateData capabilityDescriptionActivateData = new CapabilityDescriptionActivateData(cardViewData.CardCapability, _cardToken);

            _bigCardRootActivateData = new BigCardRootActivateData(bigCardShowData, cardDescriptionActivateData,
                capabilityDescriptionActivateData);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            CheckThis();

            if (IsBlock)
            {
                //Debug.Log("После canvas group.blockRaycasts это не должно вызываться");
                return;
            }

            StartReview();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            CheckThis();

            EndReview();
        }

        internal void StartReview()
        {
            CheckThis();

            _cardViewService.SetOverview(this, _bigCardRootActivateData, _cardFrame);
        }

        internal void EndReview()
        {
            CheckThis();

            _cardViewService.SetDefaultView();
        }

        public void RechangeFeature(IEnumerable<TagValuePair> givenPairs)
        {
            CheckThis();

            _cardView.RechangeFeature(givenPairs);
        }

        internal void Block()
        {
            CheckThis();

            if (gameObject.activeSelf)
                _cardFrame.Block();

            IsBlock = true;
        }

        internal void Unblock()
        {
            CheckThis();

            if (gameObject.activeSelf)
                _cardFrame.Unblock();

            IsBlock = false;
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

        private void DefineSmallSize()
        {
            _RORCardTransform.SetSize(_cardSize);
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(CardFront))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineCanvasGroup(),
            };

            return list;
        }

        [ContextMenu(nameof(DefineCanvasGroup))]
        private ComponentAttachInfo DefineCanvasGroup()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _canvasGroup, ComponentLocationTypes.InThis);
        }
        #endregion 
    }
}