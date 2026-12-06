using Menues;
using Tools;
using static UnityEngine.InputSystem.InputAction;

namespace StartMenues.InputSettings
{
    public class StartMenuInputRoot : TowerAttackDisposableClass, IWorkable
    {
        private bool _isEnable;
        private InputActions _inputActions; // readonly
        private MenuInputLogic _startMenuInputLogic; // readonly

        public bool? IsActive { get; private set; } = null;

        public StartMenuInputRoot(IMenuInputActivateWatcher startMenuInputActivateWatcher)
        {
            _startMenuInputLogic = new MenuInputLogic(startMenuInputActivateWatcher);

            _inputActions = new InputActions();

            _inputActions.StartMenu.Enter.performed += OnEnter;
            _inputActions.StartMenu.LeftArrow.performed += OnLeftArrow;
            _inputActions.StartMenu.RightArrow.performed += OnRightArrow;
            _inputActions.StartMenu.DownArrow.performed += OnDownArrow;
            _inputActions.StartMenu.UpArrow.performed += OnUpArrow;

            Deactivate();
        }

        protected override void OnDispose()
        {
            _inputActions.StartMenu.Enter.performed -= OnEnter;
            _inputActions.StartMenu.LeftArrow.performed -= OnLeftArrow;
            _inputActions.StartMenu.RightArrow.performed -= OnRightArrow;
            _inputActions.StartMenu.DownArrow.performed -= OnDownArrow;
            _inputActions.StartMenu.UpArrow.performed -= OnUpArrow;

            _inputActions?.Disable();

            _inputActions?.Dispose();
            _startMenuInputLogic.Dispose();

            _inputActions = null;
            _startMenuInputLogic = null;

            base.OnDispose();
        }

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;

            _inputActions?.Enable();
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;

            _inputActions?.Disable();
        }

        public void Pause()
        {
            CheckThis();

            _isEnable = false;
        }

        public void Unpause()
        {
            CheckThis();

            _isEnable = true;
        }

        private void OnEnter(CallbackContext context)
        {
            CheckThis();

            //Debug.Log($"Enter pressed!: {_currentLogic}");
            if (_isEnable == false)
                return;

            _startMenuInputLogic.OnEnter();
            return;
        }

        private void OnLeftArrow(CallbackContext context)
        {
            CheckThis();

            if (_isEnable == false)
                return;

            _startMenuInputLogic.OnLeftArrow();
            return;

            //Debug.Log($"LeftArrow pressed!: {_currentLogic}");
        }

        private void OnRightArrow(CallbackContext context)
        {
            CheckThis();

            if (_isEnable == false)
                return;

            _startMenuInputLogic.OnRightArrow();
            return;

            //Debug.Log($"RightArrow pressed!: {_currentLogic}");
        }

        private void OnDownArrow(CallbackContext context)
        {
            CheckThis();
            //Debug.Log($"DownArrow pressed!: {_currentLogic}");
            if (_isEnable == false)
                return;

            _startMenuInputLogic.OnDownArrow();
            return;
        }

        private void OnUpArrow(CallbackContext context)
        {
            CheckThis();
            //Debug.Log($"UpArrow pressed!: {_currentLogic}");
            if (_isEnable == false)
                return;

            _startMenuInputLogic.OnUpArrow();
            return;
        }
    }
}