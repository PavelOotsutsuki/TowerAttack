using UnityEngine;
using DG.Tweening;
using System;

namespace Tools.Utils.Movements
{
    public class Movement : TowerAttackDisposableClass
    {
        private Transform _transform;
        private Sequence _currentSequence;

        public Movement(Transform transform)
        {
            _transform = transform;
        }

        protected override void OnDispose()
        {
            if (_currentSequence != null)
            {
                if (_currentSequence.IsActive())
                {
                    _currentSequence.Kill();
                }
            }

            _transform = null;
            _currentSequence = null;

            base.OnDispose();
        }

        public void Stop()
        {
            CheckThis();

            if (_currentSequence != null)
            {
                if (_currentSequence.IsActive())
                {
                    _currentSequence.Kill();
                }
            }
        }

        public void MoveLocalInstantly(Vector2 position, Vector3 rotation)
        {
            CheckThis();

            _transform.SetLocalPositionAndRotation(position, Quaternion.Euler(rotation));
        }

        public void MoveLocalInstantly(Vector2 position, Vector3 rotation, Vector3 scaleVector)
        {
            CheckThis();

            _transform.SetLocalPositionAndRotation(position, Quaternion.Euler(rotation));
            _transform.localScale = scaleVector;
        }

        public void MoveLocalInstantly(Vector2 position, Vector3 rotation, float scaleFactor)
        {
            CheckThis();

            _transform.SetLocalPositionAndRotation(position, Quaternion.Euler(rotation));
            _transform.localScale = _transform.localScale * scaleFactor;
        }

        public void MoveInstantly(Vector2 position, Vector3 rotation, Vector3 scaleVector)
        {
            CheckThis();

            _transform.SetPositionAndRotation(position, Quaternion.Euler(rotation));
            _transform.localScale = scaleVector;
        }

        public void MoveInstantly(Vector2 position, Vector3 rotation)
        {
            CheckThis();

            _transform.SetPositionAndRotation(position, Quaternion.Euler(rotation));
        }

        public void MoveLocalSmoothly(Vector2 position, Vector3 rotation, float duration, Vector3 scaleVector, Action onCompleteCallback)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveLocalInstantly(position, rotation, scaleVector);
                onCompleteCallback.Invoke();
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOLocalMove(position, duration))
                .Join(_transform.DOLocalRotate(rotation, duration))
                .Join(_transform.DOScale(scaleVector, duration))
                .OnComplete(() => onCompleteCallback.Invoke());

                _currentSequence = sequence;
            }
        }

        public void MoveLocalSmoothly(Vector2 position, Vector3 rotation, float duration, Vector3 scaleVector)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveLocalInstantly(position, rotation, scaleVector);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOLocalMove(position, duration))
                .Join(_transform.DOLocalRotate(rotation, duration))
                .Join(_transform.DOScale(scaleVector, duration));

                _currentSequence = sequence;
            }
        }

        public void MoveLocalSmoothly(Vector2 position, Vector3 rotation, float duration)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveLocalInstantly(position, rotation);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOLocalMove(position, duration))
                .Join(_transform.DOLocalRotate(rotation, duration));

                _currentSequence = sequence;
            }
        }

        public void MoveSmoothly(Vector2 position, Vector3 rotation, float duration, Vector3 scaleVector)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveInstantly(position, rotation, scaleVector);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOMove(position, duration))
                .Join(_transform.DORotate(rotation, duration))
                .Join(_transform.DOScale(scaleVector, duration));

                _currentSequence = sequence;
            }
        }

        //public void MoveSmoothly(Vector2 position, Vector3 rotation, float duration)
        //{
        //    Sequence sequence = DOTween.Sequence()
        //    .Join(_transform.DOMove(position, duration))
        //    .Join(_transform.DORotate(rotation, duration));

        //    _currentSequence = sequence;
        //}

        public void MoveLocalLinear(Vector3 position, Vector3 rotation, float duration, Vector3 scaleVector)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveLocalInstantly(position, rotation, scaleVector);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOLocalMove(position, duration).SetEase(Ease.Linear))
                .Join(_transform.DOLocalRotate(rotation, duration).SetEase(Ease.Linear))
                .Join(_transform.DOScale(scaleVector, duration).SetEase(Ease.Linear));

                _currentSequence = sequence;
            }
        }

        public void MoveLocalLinear(Vector3 position, Vector3 rotation, float duration, Vector3 scaleVector, Action onCompleteCallback)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveLocalInstantly(position, rotation, scaleVector);
                onCompleteCallback.Invoke();
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOLocalMove(position, duration).SetEase(Ease.Linear))
                .Join(_transform.DOLocalRotate(rotation, duration).SetEase(Ease.Linear))
                .Join(_transform.DOScale(scaleVector, duration).SetEase(Ease.Linear))
                .OnComplete(() => onCompleteCallback.Invoke());

                _currentSequence = sequence;
            }
        }

        public void MoveLocalLinear(Vector3 position, Vector3 rotation, float duration)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveLocalInstantly(position, rotation);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOLocalMove(position, duration).SetEase(Ease.Linear))
                .Join(_transform.DOLocalRotate(rotation, duration).SetEase(Ease.Linear));

                _currentSequence = sequence;
            }
        }

        public void MoveLinear(Vector3 position, Vector3 rotation, float duration, Vector3 scaleVector)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveInstantly(position, rotation, scaleVector);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOMove(position, duration).SetEase(Ease.Linear))
                .Join(_transform.DORotate(rotation, duration).SetEase(Ease.Linear))
                .Join(_transform.DOScale(scaleVector, duration).SetEase(Ease.Linear));

                _currentSequence = sequence;
            }
        }

        public void MoveLinear(Vector3 position, Vector3 rotation, float duration)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveInstantly(position, rotation);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOMove(position, duration).SetEase(Ease.Linear))
                .Join(_transform.DORotate(rotation, duration).SetEase(Ease.Linear));

                _currentSequence = sequence;
            }
        }

        public void MoveLinear(Vector3 position, Vector3 rotation, float duration, Action onCompleteCallback)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveInstantly(position, rotation);
                onCompleteCallback.Invoke();
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOMove(position, duration).SetEase(Ease.Linear))
                .Join(_transform.DORotate(rotation, duration).SetEase(Ease.Linear))
                .OnComplete(() => onCompleteCallback.Invoke());

                _currentSequence = sequence;
            }
        }

        public void MoveInBack(Vector3 position, Vector3 rotation, float duration, Vector3 scaleVector)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveInstantly(position, rotation, scaleVector);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOMove(position, duration).SetEase(Ease.InBack))
                .Join(_transform.DORotate(rotation, duration).SetEase(Ease.InBack))
                .Join(_transform.DOScale(scaleVector, duration).SetEase(Ease.InBack));

                _currentSequence = sequence;
            }
        }

        public void MoveInOutBack(Vector3 position, Vector3 rotation, float duration, Vector3 scaleVector)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveInstantly(position, rotation, scaleVector);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOMove(position, duration).SetEase(Ease.InOutBack))
                .Join(_transform.DORotate(rotation, duration).SetEase(Ease.InOutBack))
                .Join(_transform.DOScale(scaleVector, duration).SetEase(Ease.InOutBack));

                _currentSequence = sequence;
            }
        }

        // Закомментил тк не нужно. А так мб и правильно. Ни разу не тестил
        public void MoveLocalInOutBack(Vector3 position, Vector3 rotation, float duration, Vector3 scaleVector)
        {
            CheckThis();

            if (Mathf.Approximately(duration, 0f))
            {
                MoveLocalInstantly(position, rotation, scaleVector);
            }
            else
            {
                Sequence sequence = DOTween.Sequence()
                .Join(_transform.DOLocalMove(position, duration).SetEase(Ease.InOutBack))
                .Join(_transform.DOLocalRotate(rotation, duration).SetEase(Ease.InOutBack))
                .Join(_transform.DOScale(scaleVector, duration).SetEase(Ease.InOutBack));

                _currentSequence = sequence;
            }
        }
    }
}