using DG.Tweening;
using UnityEngine;

namespace Tools.Loads
{
    internal class LoadText : TowerAttackMonoBehaviour
    {
        private readonly float _endScale = 1.27f;

        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Transform _transform;
        // [SerializeField] private TMP_Text _text; // Когда-то давно он был нужен, теперь не нужен

        private Sequence _currentSequence;
        private Vector3 _startScale;

        public void Init()
        {
            StartInit();

            _canvasGroup.alpha = 0;
            _startScale = _transform.localScale;

            gameObject.SetActive(false);
        }

        protected override void OnBeforeDestroy()
        {
            base.OnBeforeDestroy();

            StopSequence();

            _canvasGroup = null;
            _transform = null;
        }

        public void Activate()
        {
            CheckThis();

            gameObject.SetActive(true);
            _transform.localScale = _startScale;

            _canvasGroup.DOFade(1f, 0.5f);

            Sequence sequence = DOTween.Sequence().Join(_transform.DOScale(new Vector3(_endScale, _endScale, _endScale), 1f).SetLoops(-1, LoopType.Yoyo));

            _currentSequence = sequence;
        }

        public void Deactivate()
        {
            CheckThis();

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
    }
}