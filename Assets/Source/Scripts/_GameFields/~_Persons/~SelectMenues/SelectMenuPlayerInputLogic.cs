using Tools;
using Tools.InputSettings;

namespace GameFields.Persons.SelectMenues
{
    public class SelectMenuPlayerInputLogic : TowerAttackDisposableClass, IInputLogic, IEnterPressHandler, IQPressHandler
    {
        private IEnterPressHandler _enterPressHandler; // readonly
        private IQPressHandler _qPressHandler; // readonly

        public SelectMenuPlayerInputLogic(SelectMenuPlayer selectMenuPlayer)
        {
            _enterPressHandler = selectMenuPlayer;
            _qPressHandler = selectMenuPlayer;
        }

        protected override void OnDispose()
        {
            _enterPressHandler = null;
            _qPressHandler = null;

            base.OnDispose();
        }

        public void OnEnter()
        {
            CheckThis();

            _enterPressHandler.OnEnter();
        }

        public void OnQ()
        {
            CheckThis();

            _qPressHandler.OnQ();
        }
    }
}