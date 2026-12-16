using System.Collections.Generic;
using System.Threading;
using Cards.Insides;
using Cards.Views;
using Cards.Views.BigCardViews;
using Cards.Views.BigCardViews.Capabilities;
using Cards.Views.BigCardViews.CardDescriptions;
using Cysharp.Threading.Tasks;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameFields.Persons.LookCardMenues
{
    public class LookCardMenuCard : TowerAttackMonoBehaviour, IWorkable<LookCardMenuCardActivateData>, IPointerExitHandler, IPointerEnterHandler, IAutomaticFillComponents
    {
        [SerializeField, Min(0f)] private float _viewDuration = 0.5f;
        [SerializeField] private LookCardMenuCardViewLogic _viewLogic;
        [SerializeField] private Transform _transform;
        [SerializeField] private CardView _cardView;
        [SerializeField] private CardBlock _cardBlock;

        // private ReadOnlyTransform _ROTransform;

        //private string _descriptionMessage;
        //private CardDescription _description;
        //private BigCard _bigCard;
        private BigCardRoot _bigCardRoot;

        private BigCardRootActivateData _bigCardRootActivateData;
        //private LabelActivateData _labelData;
        // private Vector2 _bigCardSize;
        //private CardViewData _currentViewData;

        public bool? IsActive { get; private set; } = null;

        public void Init(BigCardRoot bigCardRoot, CardCapabilityDescription cardCapabilityDescription)
        {
            StartInit();
            // _ROTransform = new ReadOnlyTransform(_transform);
            // _bigCardSize = GameSettings.CardSize * 2f;
            _cardView.Init(cardCapabilityDescription);
            //_description = cardDescription;
            //_bigCard = bigCard;
            _bigCardRoot = bigCardRoot;

            _viewLogic.Init(_viewDuration);
            //gameObject.SetActive(true);

            Deactivate();
        }

        protected override void OnBeforeDestroy()
        {
            _cardView.Dispose();
            _cardBlock.Dispose();

            _viewLogic = null;
            _transform = null;
            _cardView = null;
            _cardBlock = null;
            _bigCardRoot = null;
            _bigCardRootActivateData = null;

            base.OnBeforeDestroy();
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            Block();
            HideAll();

            gameObject.SetActive(false);
        }

        public void Activate(LookCardMenuCardActivateData data)
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            Block();

            _cardView.FillData(data.CardViewData);
            //_descriptionMessage = data.CardViewData.Description;
            //BigCardShowData showData = new BigCardShowData(_bigCardSize, _ROTransform, data.CardViewData);
            CardDescriptionActivateData cardDescriptionActivateData = new CardDescriptionActivateData(data.CardViewData.Description, data.Token);

            _bigCardRootActivateData = new BigCardRootActivateData(null, cardDescriptionActivateData, null);

            LookCardMenuCardViewLogicData lookCardMenuCardViewLogicData = new LookCardMenuCardViewLogicData(data.CardHeight, data.CardWidth);

            _viewLogic.Show(lookCardMenuCardViewLogicData);

            WaitingToUnblock(data.Token).Forget();

            gameObject.SetActive(true);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            CheckThis();
            //_description.Show(_labelData);

            //BigCardShowData showData = new BigCardShowData(_bigCardSize, _ROTransform, _currentViewData);

            //_bigCard.Show(showData);

            _bigCardRoot.Activate(_bigCardRootActivateData);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            CheckThis();

            HideAll();
        }

        private void HideAll()
        {
            _bigCardRoot.Deactivate();
        }

        private async UniTask WaitingToUnblock(CancellationToken token)
        {
            //yield return new WaitForSeconds(ViewDuration);
            await UniTask.WaitUntil(() => _viewLogic.IsComplete, cancellationToken: token);

            Unblock();
        }

        private void Block()
        {
            _cardBlock.Block();
        }

        private void Unblock()
        {
            //if (gameObject.activeSelf == true && _cardBlock.IsBlock)
            //    Debug.Log("Заблочен + активен");


            _cardBlock.Unblock();
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(LookCardMenuCard))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineDiscoverViewLogic(),
                DefineTransform()
            };

            return list;
        }

        [ContextMenu(nameof(DefineDiscoverViewLogic))]
        private ComponentAttachInfo DefineDiscoverViewLogic()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _viewLogic, ComponentLocationTypes.InThis);
        }

        [ContextMenu(nameof(DefineTransform))]
        private ComponentAttachInfo DefineTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _transform, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}