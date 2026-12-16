using Tools;
using Tools.InputSettings;

namespace GameFields.Persons.LookCardMenues
{
    public class LookCardMenuPlayerInputLogic : TowerAttackDisposableClass, IInputLogic, IEnterPressHandler, IRightArrowPressHandler, ILeftArrowPressHandler
    {
        private IEnterPressHandler _enterPressHandler; // readonly
        private IRightArrowPressHandler _rightArrowPressHandler; // readonly
        private ILeftArrowPressHandler _leftArrowPressHandler; // readonly

        public LookCardMenuPlayerInputLogic(LookCardMenuPlayer lookCardMenuPlayer)
        {
            _enterPressHandler = lookCardMenuPlayer;
            _rightArrowPressHandler = lookCardMenuPlayer;
            _leftArrowPressHandler = lookCardMenuPlayer;
        }

        protected override void OnDispose()
        {
            _enterPressHandler = null;
            _rightArrowPressHandler = null;
            _leftArrowPressHandler = null;

            base.OnDispose();
        }

        public void OnEnter()
        {
            CheckThis();

            _enterPressHandler.OnEnter();
        }

        public void OnRightArrow()
        {
            CheckThis();

            _rightArrowPressHandler.OnRightArrow();
        }

        public void OnLeftArrow()
        {
            CheckThis();

            _leftArrowPressHandler.OnLeftArrow();
        }
    }
}