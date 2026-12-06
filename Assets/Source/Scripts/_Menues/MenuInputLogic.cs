using Tools;
using Tools.InputSettings;

namespace Menues
{
    public class MenuInputLogic : TowerAttackDisposableClass, IInputLogic, IEnterPressHandler, IDownArrowPressHandler, IUpArrowPressHandler, ILeftArrowPressHandler, IRightArrowPressHandler
    {
        private IMenuInputActivateWatcher _menuInputActivateWatcher; // readonly

        public MenuInputLogic(IMenuInputActivateWatcher fightMenuInputActivateWatcher)
        {
            _menuInputActivateWatcher = fightMenuInputActivateWatcher;
        }

        protected override void OnDispose()
        {
            _menuInputActivateWatcher = null;

            base.OnDispose();
        }

        public void OnEnter()
        {
            CheckThis();

            _menuInputActivateWatcher.CurrentMenuButtonInputHandler.OnEnterPress();
        }

        public void OnDownArrow()
        {
            CheckThis();

            _menuInputActivateWatcher.CurrentMenuButtonInputHandler.OnDownArrow();
        }

        public void OnUpArrow()
        {
            CheckThis();

            _menuInputActivateWatcher.CurrentMenuButtonInputHandler.OnUpArrow();
        }

        public void OnLeftArrow()
        {
            CheckThis();

            _menuInputActivateWatcher.CurrentMenuButtonInputHandler.OnLeftArrow();
        }

        public void OnRightArrow()
        {
            CheckThis();

            _menuInputActivateWatcher.CurrentMenuButtonInputHandler.OnRightArrow();
        }
    }
}