using Cards;
using UnityEngine;
using Tools;
using Cysharp.Threading.Tasks;
using Tools.Utils.Movements;
using GameFields.CommonAnimations;
using Cards.Views;
using System.Threading;

namespace GameFields.DiscardPiles
{
    public class DiscardCardAnimation : TowerAttackDisposableClass
    {
        private Card _card; // readonly
        private ReadOnlyTransform _readOnlyCardTransform; // readonly
        private Movement _cardMovement; // readonly

        private InvertCardAnimation _invertCardAnimation; // readonly

        private DiscardCardAnimationData _data; // readonly
        private Transform _container; // readonly
        private CallbackHandler _callbackHandler; // readonly

        public DiscardCardAnimation(DiscardCardAnimationData data, Transform container, Card card, CallbackHandler callbackHandler)
        {
            _data = data;
            _container = container;
            _callbackHandler = callbackHandler;

            _invertCardAnimation = new InvertCardAnimation(_data.InvertCardAnimationData);

            _card = card;
            _readOnlyCardTransform = _card.RORTransform;
            _cardMovement = _card.CardMovement;
        }

        protected override void OnDispose()
        {
            _invertCardAnimation.Dispose();

            _card = null;
            _readOnlyCardTransform = null;
            _cardMovement = null;
            _invertCardAnimation = null;
            _data = null;
            _container = null;
            _callbackHandler = null;

            base.OnDispose();
        }

        public void Play(CancellationToken token)
        {
            CheckThis();

            DiscardingCard(token).Forget();
        }

        private async UniTask DiscardingCard(CancellationToken token)
        {
            _readOnlyCardTransform.SetParent(_container);

            _card.SetDiscardSide();

            _card.SetActiveInteraction(false);
            _card.SetSide(SideType.Front);

            IncreaseCard();
            await UniTask.WaitForSeconds(_data.CardIncreaseDuration + _data.DelayAfterIncrease, cancellationToken: token);

            _invertCardAnimation.Play(_card, token);

            await UniTask.WaitUntil(() => _invertCardAnimation.IsComplete, cancellationToken: token);

            _callbackHandler.Complete();
        }

        private void IncreaseCard()
        {
            Vector3 startPosition = _readOnlyCardTransform.GetPosition();

            _cardMovement.MoveInstantly(startPosition, _data.StartRotation, _data.StartScaleVector);
            _cardMovement.MoveSmoothly(_readOnlyCardTransform.GetPosition(), _readOnlyCardTransform.GetRotationVector(), _data.CardIncreaseDuration, _card.DefaultScaleVector);
        }
    }
}