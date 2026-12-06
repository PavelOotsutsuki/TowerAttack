using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Tools.CommonAnimations
{
    public class ShakeAnimation : TowerAttackDisposableClass
    {
        private ShakeAnimationData _data; // readonly
        private Transform _targetTransform; // readonly

        private ShakeAnimation _cameraShakeAnimation; // readonly

        public ShakeAnimation(ShakeAnimationConfig config, bool isIncludeCamera = true)
        {
            _data = config.Data;
            _targetTransform = config.TargetTransform;

            if (isIncludeCamera)
                _cameraShakeAnimation = new ShakeAnimation();
        }

        protected override void OnDispose()
        {
            _cameraShakeAnimation?.Dispose();

            _data = null;
            _targetTransform = null;
            _cameraShakeAnimation = null;

            base.OnDispose();
        }
        public ShakeAnimation()
        {
            _data = new ShakeAnimationData();

            _targetTransform = Camera.main.transform;
        }

        public void Play(CancellationToken token)
        {
            CheckThis();

            _cameraShakeAnimation?.Play(token);

            Shaking(token).Forget();
        }

        private async UniTask Shaking(CancellationToken token)
        {
            float duration = _data.Duration;
            Vector3 originalPosition = _targetTransform.position;

            float x;
            float y;
            float timeLeft = Time.time;

            while ((timeLeft + duration) > Time.time)
            {
                x = Random.Range(_data.MinOffsetX, _data.MaxOffsetX);
                y = Random.Range(_data.MinOffsetY, _data.MaxOffsetY);

                _targetTransform.position = new Vector3(originalPosition.x + x, originalPosition.y + y, originalPosition.z);

                await UniTask.WaitForSeconds(_data.Delay, cancellationToken: token);
            }

            _targetTransform.position = originalPosition;
        }
    }
}