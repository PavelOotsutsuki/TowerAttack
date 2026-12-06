using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Tools;
using System;
using System.Reflection;

namespace GameFields.Backgrounds
{
    public class BackgroundLogic1 : TowerAttackMonoBehaviour
    {
        [SerializeField] private Sprite[] _backgrounds;

        private SmoothlyImageChanger _smoothlyImageChanger;
        private CancellationToken _fightToken;

        private Queue<Sprite> _backgroundsQueue = new Queue<Sprite>(); // readonly

        private bool _isInit = false;

        public void Init(SmoothlyImageChanger smoothlyImageChanger, CancellationToken fightToken)
        {
            if (_isInit)
                throw new Exception($"Объект {GetType().Name} уже проинициализирован!");

            _isInit = true;

            _smoothlyImageChanger = smoothlyImageChanger;
            _fightToken = fightToken;
        }

        public void Activate()
        {
            if (_isInit == false)
                throw new Exception($"Объект {GetType().Name} не проинициализирован!");

            Activating(_fightToken).Forget();
        }

        protected override void OnBeforeDestroy()
        {
            base.OnBeforeDestroy();

            _backgrounds = null;
            _smoothlyImageChanger = null;
            _backgroundsQueue = null;
        }

        private async UniTask Activating(CancellationToken token)
        {
            try
            {
                if (_backgroundsQueue.Count == 0)
                    FillQueue();

                Sprite currentBackground = _backgroundsQueue.Dequeue();
                _smoothlyImageChanger.SetImageInstantly(currentBackground);

                while (_backgroundsQueue.Count > 0)
                {
                    await UniTask.WaitForSeconds(360f, cancellationToken: token);
                    currentBackground = _backgroundsQueue.Dequeue();
                    _smoothlyImageChanger.SetImageSmoothly(currentBackground);
                }
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"ОТМЕНА ТОКЕНА: {MethodBase.GetCurrentMethod().DeclaringType.Name}: {GetType().Name}");
            }
        }

        private void FillQueue()
        {
            foreach (Sprite sprite in _backgrounds)
            {
                _backgroundsQueue.Enqueue(sprite);
            }
        }
    }
}