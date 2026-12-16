using Tools;
using Tools.InputSettings;

namespace GameFields.EndTurnButtons
{
    public class EndTurnButtonInputLogic : TowerAttackDisposableClass, IInputLogic, IEnterPressHandler
    {
        private IDeactivatable _endTurnButtonDeactivatable; // readonly

        public EndTurnButtonInputLogic(IDeactivatable endTurnButtonDeactivatable)
        {
            _endTurnButtonDeactivatable = endTurnButtonDeactivatable;
        }

        protected override void OnDispose()
        {
            _endTurnButtonDeactivatable = null;

            base.OnDispose();
        }

        public void OnEnter()
        {
            CheckThis();
            
            _endTurnButtonDeactivatable.Deactivate();
        }
    }
}