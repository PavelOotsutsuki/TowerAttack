using UnityEngine;
using Tools;
using UnityEngine.EventSystems;
using Tools.Extensions;
using Cards.DependencyInterlayers;
using Cysharp.Threading.Tasks;
using System.Threading;
using Tools.Utils;

namespace Cards.Insides
{
    internal class CardDragAndDrop : TowerAttackMonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
    {
        private CancellationTokenSource _viewCardAfterDropCTS;
        private bool _isForciblyDrag;
        private bool _isNotDraggable;
        private Transform _cardTransform;

        private CardDragAndDropActions _cardDragAndDropActions;
        private CancellationToken _cardToken;

        private PointerEventData _currentEventData;

        public bool IsDragable { get; private set; }

        internal void Init(Transform cardTransform, CardDragAndDropActions cardDragAndDropActions, CancellationToken cardToken)
        {
            StartInit();

            _cardTransform = cardTransform;
            _cardDragAndDropActions = cardDragAndDropActions;
            _isForciblyDrag = false;
            IsDragable = false;
            _isNotDraggable = false;
            _cardToken = cardToken;
        }

        protected override void OnBeforeDestroy()
        {
            Utils.DestroyCTS(ref _viewCardAfterDropCTS);

            _cardTransform = null;
            _cardDragAndDropActions = null;
            _currentEventData = null;

            base.OnBeforeDestroy();
        }

        public void ResetDrag()
        {
            CheckThis();

            IsDragable = false;
            _isForciblyDrag = false;
        }

        public void BlockDrag()
        {
            CheckThis();

            //Debug.Log(_cardTransform.gameObject.name + ": BlockDrag");

            if (_currentEventData is null)
                return;

            //if (_currentEventData != null)
            //{
            //    Debug.Log("Not Reset: BlockDrag!");
            //    //_currentEventData.Reset();
            //}

            _isForciblyDrag = true;

            StartEndDragActions();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            CheckThis();

            //Debug.Log(_cardTransform.gameObject.name + ": OnBeginDrag");

            if (_cardDragAndDropActions.CanDrag() == false)
            {
                _isNotDraggable = true;

                //if (_currentEventData != null)
                //{
                //    Debug.Log("Not Reset: OnBeginDrag!");
                //    //_currentEventData.Reset();
                //}
                return;
            }

            _currentEventData = eventData;

            if (IsDragable)
            {
                return;
            }

            IsDragable = true;
            _isForciblyDrag = false;

            _cardDragAndDropActions.StartDrag();
        }

        public void OnDrag(PointerEventData eventData)
        {
            CheckThis();

            //Debug.Log(_cardTransform.gameObject.name + ": OnDrag");
            _currentEventData = eventData;

            if (IsDragable == false)
            {
                return;
            }

            _cardTransform.position = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            CheckThis();

            //Debug.Log(_cardTransform.gameObject.name + ": OnEndDrag");
            if (IsDragable == false)
                return;

            if (_isNotDraggable)
            {
                _isNotDraggable = false;
                return;
            }

            if (_isForciblyDrag)
            {
                ResetDrag();

                return;
            }

            if (_cardDragAndDropActions.IsPlayable() && EventSystem.current.TryGetComponentInRaycasts(eventData, out ITableDrop tablePlace))
            {
                if (_cardDragAndDropActions.CanDrop(tablePlace))
                {
                    IsDragable = false;
                    _cardDragAndDropActions.PlayCard();
                    return;
                }
            }

            if (_cardDragAndDropActions.IsAttackable() && EventSystem.current.TryGetComponentInRaycasts(eventData, out IPlayerAttackable cardAttackZone))
            {
                IsDragable = false;
                enabled = false;
                _cardDragAndDropActions.Attack(cardAttackZone);
                return;
            }

            if (_cardDragAndDropActions.IsForgable() && EventSystem.current.TryGetComponentInRaycasts(eventData, out IForging forgingZone))
            {
                IsDragable = false;
                enabled = false;
                _cardDragAndDropActions.StartForging(forgingZone);
                return;
            }

            if (_cardDragAndDropActions.IsHandTransferable() && EventSystem.current.TryGetComponentInRaycasts(eventData, out IHandTransferable handTransferZone))
            {
                IsDragable = false;
                enabled = false;
                _cardDragAndDropActions.StartHandTransfing(handTransferZone);
                return;
            }

            enabled = false;
            _cardDragAndDropActions.StartEndDrag();

            StartEndDragActions();
        }

        private void StartEndDragActions()
        {
            //Debug.Log(_cardTransform.gameObject.name + ": StartEndDragActions");
            Utils.DestroyCTS(ref _viewCardAfterDropCTS);
            _viewCardAfterDropCTS = CancellationTokenSource.CreateLinkedTokenSource(_cardToken);

            //if (_viewCardAfterDropCTS != null)
            //{
            //    StopCoroutine(_viewCardAfterDropCTS);
            //}

            ViewCardAfterDrop(_cardDragAndDropActions.ReturnInHandDuration, _currentEventData, _viewCardAfterDropCTS.Token).Forget();
            _cardDragAndDropActions.ReturnInHand(_cardDragAndDropActions.ReturnInHandDuration);
        }

        private async UniTask ViewCardAfterDrop(float endDuration, PointerEventData eventData, CancellationToken token)
        {
            await UniTask.WaitForSeconds(endDuration, cancellationToken: token);

            IsDragable = false;

            EventSystem.current.TryGetComponentInRaycasts(eventData, out CardDragAndDrop cardDragAndDrop);

            _cardDragAndDropActions.OnReturnInHand(cardDragAndDrop == this);
        }
    }
}