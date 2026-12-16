using System;
using Cysharp.Threading.Tasks;
using Tools.Settings;
using UnityEngine;

namespace Tools
{
    public abstract class TowerAttackMonoBehaviour : MonoBehaviour
    {
        protected uint DelayForCheckObjectOnExists = GameSettings.DelayForCheckObjectOnExists;
        private bool _isInit = false;
        private bool _isDestroyed = false;

        private string _ownerPath = null;

        protected void StartInit()
        {
            // if (_isInit)
            //     throw new Exception($"Объект {GetType().Name} уже проинициализирован!");

            // _isInit = true;
            // if (gameObject.activeSelf == false)
            // {
            //     gameObject.SetActive(true);
            //     // WaitUntilDeactivate().Forget();
            //     gameObject.SetActive(false);
            // }

            // gameObject.GetCancellationTokenOnDestroy().Register(OnDestroyCancellation);
            Utils.Utils.StartInit_Monobeh(ref _isInit, GetType().Name, this.gameObject, OnDestroy, ref _ownerPath);
        }

        // private async UniTask WaitUntilDeactivate()
        // {
        //     await UniTask.WaitForSeconds(2f);
        //     gameObject.SetActive(false);
        // }

        protected void CheckThis()
        {
            CheckThisIsInit();
            CheckThisIsAlive();
        }

        protected void CheckThisIsInit()
        {
            // if (_isInit == false)
            //     throw new Exception($"Объект {GetType().Name} не проинициализирован!");
            Utils.Utils.CheckThisIsInit_Monobeh(_isInit, GetType().Name);
        }

        protected void CheckThisIsAlive()
        {
            // if (this == null)
            //     throw new Exception($"Объект {GetType().Name} уже уничтожен!");
            Utils.Utils.CheckThisIsAlive_Monobeh(this, GetType().Name);
        }

        private void OnDestroy()
        {
            if (_isDestroyed)
                return;

            _isDestroyed = true;
            OnDestroyCancellation();
        }

        private void OnDestroyCancellation()
        {
            OnBeforeDestroy();

            // if (GetType().Name != "BackgroundLogic1")
            //     return;

#if UNITY_EDITOR
            // WeakReference weakRef = new WeakReference(this);
            // UniTask.Delay(Convert.ToInt32(DelayForCheckObjectOnExists)).ContinueWith(() =>
            // {
            //     GC.Collect();
            //     // GC.WaitForPendingFinalizers();
            //     // GC.Collect();

            //     if (weakRef.IsAlive)
            //         Debug.LogError($"🚨 УТЕЧКА: {GetType().Name} всё ещё жив!");
            //     else
            //         Debug.Log($"✅ {GetType().Name} собран GC.");
            // }).Forget();
            Utils.Utils.CheckObjectOnExists(this, GetType().Name, _ownerPath, Convert.ToInt32(DelayForCheckObjectOnExists));
#endif
        }

        protected virtual void OnBeforeDestroy() { }
    }
}