using UnityEngine;

namespace Tools.UI
{
    public class PointerDisableSettingsRoot : TowerAttackDisposableClass
    {
        private PointerDisableSettings _onPointerExit; // readonly

        public PointerDisableSettingsRoot()
        {
            _onPointerExit = new PointerDisableSettings();
        }

        //TEST!!!
        public PointerDisableSettingsRoot(GameObject owner) : base(owner)
        {
            _onPointerExit = new PointerDisableSettings();
        }

        public PointerDisableSettings OnPointerExit { get { CheckThis(); return _onPointerExit; } }

        protected override void OnDispose()
        {
            _onPointerExit = null;

            base.OnDispose();
        }
    }
}