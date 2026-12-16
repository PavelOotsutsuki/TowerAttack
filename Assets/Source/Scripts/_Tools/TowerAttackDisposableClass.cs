using System;
using System.Diagnostics;
using Tools.Settings;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Tools
{
    public abstract class TowerAttackDisposableClass : Disposable
    {
        private const string DisposedFeature = "✅";
        private const string NoDisposedFeature = "❌";
        protected uint DelayForCheckObjectOnExists = GameSettings.DelayForCheckObjectOnExists;

        private readonly string _creationStackTrace;
        private readonly string _ownerPath = null;

        private bool _isDisposed = false;

#if UNITY_EDITOR
        public TowerAttackDisposableClass()
        {
            _creationStackTrace = new StackTrace(true).ToString();
        }

        public TowerAttackDisposableClass(GameObject owner) : this()
        {
            _ownerPath = owner.name;
            Transform parent = owner.transform.parent;
            Transform current = owner.transform;

            while (parent != null)
            {
                int index = current.GetSiblingIndex();
                _ownerPath = $"{parent.name}[{index}]/{_ownerPath}";
                current = parent;
                parent = current.parent;
            }
        }
#endif
        ~TowerAttackDisposableClass()
        {
            string feature = _isDisposed ? DisposedFeature : NoDisposedFeature;
            Debug.Log($"Destructor: {GetType().Name}() Disposed: {feature} _creationStackTrace: {_creationStackTrace}");

            if (_ownerPath != null)
                Debug.Log($"{GetType().Name}: _owner = {_ownerPath}");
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
            Utils.Utils.CheckObjectOnExists(this, GetType().Name, _ownerPath, Convert.ToInt32(DelayForCheckObjectOnExists));
#endif
        }

        protected virtual void OnDispose()
        { }
    }
}