using System;
using DG.Tweening;
using UnityEngine;

namespace Tools.Loads
{
    internal class LoadText : MonoBehaviour
    {
        private readonly float _endScale = 1.27f;

        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Transform _transform;
        // [SerializeField] private TMP_Text _text; // Когда-то давно он был нужен, теперь не нужен

        private Sequence _currentSequence;
        private Vector3 _startScale;

        private bool _isInit = false;

        public void Init()
        {
            if (_isInit)
                throw new Exception($"Объект {GetType().Name} уже проинициализирован!");

            _isInit = true;

            _canvasGroup.alpha = 0;
            _startScale = _transform.localScale;

            gameObject.SetActive(false);
        }

        public void Activate()
        {
            if (_isInit == false)
                throw new Exception($"Объект {GetType().Name} не проинициализирован!");

            gameObject.SetActive(true);
            _transform.localScale = _startScale;

            _canvasGroup.DOFade(1f, 0.5f);

            Sequence sequence = DOTween.Sequence().Join(_transform.DOScale(new Vector3(_endScale, _endScale, _endScale), 1f).SetLoops(-1, LoopType.Yoyo));

            _currentSequence = sequence;
        }

        public void Deactivate()
        {
            if (_isInit == false)
                throw new Exception($"Объект {GetType().Name} не проинициализирован!");

            _canvasGroup.DOFade(0f, 0.5f).OnComplete(() => OnDeactivate());
        }

        private void OnDeactivate()
        {
            StopSequence();

            gameObject.SetActive(false);
        }

        private void StopSequence()
        {
            if (_currentSequence != null)
            {
                if (_currentSequence.IsActive())
                {
                    _currentSequence.Kill();
                }

                _currentSequence = null;
            }
        }

        private void OnDestroy()
        {
            StopSequence();

            _canvasGroup = null;
            _transform = null;
        }
    }
}