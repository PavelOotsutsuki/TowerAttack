using GameFields.FightMenues;
using GameFields.Histories;
using Tools;

namespace GameFields
{
    public class FightButtonsActivator : TowerAttackDisposableClass, IWorkable
    {
        private IWorkable _fightMenuActivateButton; // readonly
        private IWorkable _historyMenuActivateButton; // readonly

        public FightButtonsActivator(FightMenuActivateButton fightMenuActivateButton, HistoryMenuActivateButton historyMenuActivateButton)
        {
            _fightMenuActivateButton = fightMenuActivateButton;
            _historyMenuActivateButton = historyMenuActivateButton;
        }

        protected override void OnDispose()
        {
            _fightMenuActivateButton = null;
            _historyMenuActivateButton = null;
            
            base.OnDispose();
        }

        public bool? IsActive { get; private set; } = null;

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            _fightMenuActivateButton.Activate();
            _historyMenuActivateButton.Activate();
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            _fightMenuActivateButton.Deactivate();
            _historyMenuActivateButton.Deactivate();
        }
    }
}