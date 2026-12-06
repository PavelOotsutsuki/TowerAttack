using System;
using Tools.Settings;
using UnityEngine;

namespace Tools
{
    public abstract class TowerAttackMonoBehaviour : MonoBehaviour
    {
        protected uint DelayForCheckObjectOnExists = GameSettings.DelayForCheckObjectOnExists;
        private bool _isInit = false;

        protected void StartInit()
        {
            // if (_isInit)
            //     throw new Exception($"Объект {GetType().Name} уже проинициализирован!");

            // _isInit = true;
            if (gameObject.activeSelf == false)
            {
                gameObject.SetActive(true);
                gameObject.SetActive(false);
            }

            Utils.Utils.StartInit_Monobeh(ref _isInit, GetType().Name);
        }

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
            Utils.Utils.CheckObjectOnExists(this, GetType().Name, Convert.ToInt32(DelayForCheckObjectOnExists));
#endif
        }

        protected virtual void OnBeforeDestroy() { }
    }
}