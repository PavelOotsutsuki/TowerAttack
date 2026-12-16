using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Tools;
using Tools.CommonAnimations;
using UnityEngine;
using UnityEngine.UI;

namespace GameFields.Persons.Towers
{
    public class BoomAnimation : TowerAttackDisposableClass
    {
        private TowerSeat _towerSeat; // readonly
        private Stone[] _stones; // readonly
        private ReadOnlyRectTransform _RORectTransform; // readonly
        private ShakeAnimation _shakeAnimation; // readonly

        private BoomAnimationData _data; // readonly

        public BoomAnimation(BoomAnimationConfig config)
        {
            _towerSeat = config.TowerSeat;
            _stones = config.Stones;
            _RORectTransform = config.RORectTransform;

            _data = config.Data;

            _shakeAnimation = new ShakeAnimation(config.Data.ShakeAnimationConfig);
        }

        protected override void OnDispose()
        {
            _shakeAnimation.Dispose();

            _towerSeat = null;
            _stones = null;
            _RORectTransform = null;
            _shakeAnimation = null;
            _data = null;

            base.OnDispose();
        }

        public void Play(CancellationToken token)
        {
            CheckThis();

            BoomProcessing(token).Forget();
        }

        private async UniTask BoomProcessing(CancellationToken token)
        {
            Image targetImage = _towerSeat.Card.Background;

            float duration = _data.Duration;
            float timeInWork = 0f;

            Color startColor = targetImage.color;
            Color newCardColor = _data.NewCardColor;

            while (timeInWork < duration)
            {
                timeInWork += Time.deltaTime;

                if (timeInWork > duration)
                {
                    timeInWork = duration;
                }

                targetImage.color = Color.Lerp(startColor, newCardColor, timeInWork / duration);

                await UniTask.NextFrame(cancellationToken: token);
            }

            _shakeAnimation.Play(token);

            _towerSeat.Card.Kill();

            Image towerImage = _towerSeat.Image;
            towerImage.color = _data.TowerImageColor;
            Color endAshesDisappearColor = new Color(towerImage.color.r, towerImage.color.g, towerImage.color.b, 0f);

            await UniTask.WaitForSeconds(_data.DelayAfterBoomCard, cancellationToken: token);

            towerImage.DOColor(endAshesDisappearColor, _data.DurationAshesDisappear);

            foreach (Stone stone in _stones)
            {
                stone.Boom(_RORectTransform.GetHeight());

                await UniTask.WaitForSeconds(_data.DelayBetweenStonesBoom, cancellationToken: token);
            }
        }
    }
}