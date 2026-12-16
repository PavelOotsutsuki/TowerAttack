using System;
using Tools.Settings;
using UnityEditor;
using UnityEngine;

namespace Tools
{
    [Serializable]
    public abstract class TowerAttackSerializableDisposableClass : SerializableDisposable
    {
        private const string DisposedFeature = "✅";
        private const string NoDisposedFeature = "❌";
        protected uint DelayForCheckObjectOnExists = GameSettings.DelayForCheckObjectOnExists;

        private bool _isDisposed = false;
        private bool _isInit = false;
        
#if UNITY_EDITOR
        ~TowerAttackSerializableDisposableClass()
        {
            if (EditorApplication.isPlaying)
            {
                string feature = _isDisposed ? DisposedFeature : NoDisposedFeature;
                Debug.Log($"Destructor: {GetType().Name}() Disposed: {feature}");
            }
        }
#endif
        protected void StartInit()
        {
            Utils.Utils.StartInit_Serializable(ref _isInit, GetType().Name);
        }

        protected void CheckThis()
        {
            CheckThisIsInit();
            CheckThisIsAlive();
        }

        protected void CheckThisIsInit()
        {
            Utils.Utils.CheckThisIsInit_Monobeh(_isInit, GetType().Name);
        }

        protected void CheckThisIsAlive()
        {
            Utils.Utils.CheckThis_Disposable(_isDisposed, GetType().Name);
        }

        public sealed override void Dispose()
        {
            if (Utils.Utils.Dispose_Disposable(ref _isDisposed, GetType().Name) == false)
                return;

            OnDispose();

#if UNITY_EDITOR
            Utils.Utils.CheckObjectOnExists(this, GetType().Name, null, Convert.ToInt32(DelayForCheckObjectOnExists));
#endif
        }

        protected virtual void OnDispose()
        { }
    }
}