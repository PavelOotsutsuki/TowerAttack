using System;
using Tools.Settings;
using UnityEngine;

namespace Tools
{
    public abstract class TowerAttackDisposableClass : Disposable
    {
        private const string DisposedFeature = "✅";
        private const string NoDisposedFeature = "❌";
        protected uint DelayForCheckObjectOnExists = GameSettings.DelayForCheckObjectOnExists;

        private bool _isDisposed = false;

        ~TowerAttackDisposableClass()
        {
            string feature = _isDisposed ? DisposedFeature : NoDisposedFeature;
            Debug.Log($"Destructor: {GetType().Name}() Disposed: {feature}");
        }

        protected void CheckThis()
        {
            Utils.Utils.CheckThis_Disposable(_isDisposed, GetType().Name);
        }

        public sealed override void Dispose()
        {
            // if (_isDisposed)
            // {
            //     Debug.Log($"⚠️ Лишний Dispose() {GetType().Name}-а");
            //     return;
            // }

            // _isDisposed = true;
            // Debug.Log($"☑️ Dispose: {GetType().Name}()");
            if (Utils.Utils.Dispose_Disposable(ref _isDisposed, GetType().Name) == false)
                return;

            OnDispose();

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

        protected virtual void OnDispose()
        { }
    }
}