using Tools;

namespace GameFields.Persons.Tables
{
    public class TableActivator : TowerAttackDisposableClass, IWorkable
    {
        private ITableActivator _tableActivator; // readonly

        public TableActivator(ITableActivator tableActivator)
        {
            _tableActivator = tableActivator;
        }

        protected override void OnDispose()
        {
            _tableActivator = null;
            
            base.OnDispose();
        }

        public bool? IsActive { get; private set; } = null;

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            _tableActivator.Activate();
        }

        public void Deactivate()
        {
             CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            _tableActivator.Deactivate();
        }
    }
}