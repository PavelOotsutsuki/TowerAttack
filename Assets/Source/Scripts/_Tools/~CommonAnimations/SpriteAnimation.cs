using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Cysharp.Threading.Tasks;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.UI;

namespace Tools.CommonAnimations
{
    public abstract class SpriteAnimation : TowerAttackMonoBehaviour, ICompletable, IWorkable<SpriteAnimationActivateData>, IAutomaticFillComponents
    {
        [SerializeField] private Image _image;
        [SerializeField] private List<Sprite> _animSprites; //Возможно, стоит заменить на массив
        [SerializeField] private float _duration;

        private Sprite _defaultView;
        private Sprite _activeView;

        private bool _isComplete;

        public float Duration { get { CheckThis(); return _duration; } }
        public bool? IsActive { get; private set; } = null;

        public bool IsComplete { get { CheckThis(); return _isComplete; } }

        public void Init()
        {
            StartInit();

            IsActive = false;
            _isComplete = false;

            _defaultView = _animSprites[0];
            _activeView = _animSprites[_animSprites.Count - 1];

            _image.sprite = _defaultView;
        }

        protected override void OnBeforeDestroy()
        {
            _image = null;
            _animSprites = null;
            _defaultView = null;
            _activeView = null;

            base.OnBeforeDestroy();
        }

        public void Activate(SpriteAnimationActivateData data)
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            _image.sprite = data.IsActiveView ? _activeView : _defaultView;

            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            gameObject.SetActive(false);
        }

        public void Play(CancellationToken token)
        {
            CheckThis();

            _isComplete = false;

            SpriteAnimationActivateData data = new SpriteAnimationActivateData(false);

            Activate(data);

            StartingAnimation(token).Forget();
        }

        private async UniTask StartingAnimation(CancellationToken token)
        {
            try
            {
                //Debug.Log("Начало " + _animSprites.Count + " задержка " + _duration / _animSprites.Count);
                float delay = _duration / _animSprites.Count;

                int counter = 0;
                float startTime = Time.time; // Используем Time.time вместо DateTime

                foreach (Sprite sprite in _animSprites)
                {
                    counter++;
                    _image.sprite = sprite;

                    // Вычисляем, когда должен произойти следующий кадр
                    float nextFrameTime = startTime + (delay * counter);
                    float waitTime = nextFrameTime - Time.time;

                    //Debug.Log($"Процесс {counter}/{_animSprites.Count}. waitTime: {waitTime:F3}s, nextFrameTime: {nextFrameTime:F3}, currentTime: {Time.time:F3}");

                    // Ждем только если еще есть время до следующего кадра
                    if (waitTime > 0)
                    {
                        await UniTask.Delay(TimeSpan.FromSeconds(waitTime), cancellationToken: token);
                    }
                }

                _isComplete = true;
                //float elapsedTime = Time.time - startTime;
                //Debug.Log($"Конец {_animSprites.Count}. Время: {elapsedTime:F3}s");
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"ОТМЕНА ТОКЕНА: {MethodBase.GetCurrentMethod().DeclaringType.Name}: {GetType().Name}");
            }
        }

        #region AutomaticFillComponents

        [ContextMenu(nameof(DefineAllComponents) + nameof(SpriteAnimation))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineImage()
            };

            return list;
        }

        [ContextMenu(nameof(DefineImage))]
        private ComponentAttachInfo DefineImage()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _image, ComponentLocationTypes.InThis);
        }

        #endregion
    }
}