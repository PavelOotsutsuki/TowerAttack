using Tools;

namespace GameFields.Persons.SelectMenues
{
    public abstract class SelectNumberClickHandler : TowerAttackDisposableClass
    {
        protected readonly int NeedForActivate;
        private IWorkable _selectButton; // readonly

        private int _activateCounter;

        public SelectNumberClickHandler(int needForActivate, IWorkable selectButton)
        {
            NeedForActivate = needForActivate;
            _selectButton = selectButton;

            ActivateCounter = 0;
        }

        protected override void OnDispose()
        {
            _selectButton = null;

            base.OnDispose();
        }

        protected int ActivateCounter
        {
            get
            {
                return _activateCounter;
            }
            set
            {
                _activateCounter = value;

                if (_activateCounter == NeedForActivate)
                {
                    _selectButton.Activate();
                }
                else
                {
                    _selectButton.Deactivate();
                }
            }
        }

        public abstract bool CanBeClicked(SelectNumber currentNumber);
        public abstract void OnEnterClick();
        public abstract void OnExitClick();

        public void Reset()
        {
            CheckThis();

            ActivateCounter = 0;
        }
    }
}