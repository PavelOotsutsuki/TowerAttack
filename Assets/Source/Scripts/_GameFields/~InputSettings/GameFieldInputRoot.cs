using System;
using System.Collections.Generic;
using GameFields.EndTurnButtons;
using GameFields.Persons;
using GameFields.Persons.EnemyProcessImitations;
using GameFields.Persons.LookCardMenues;
using GameFields.Persons.SelectMenues;
using Menues;
using Tools;
using Tools.InputSettings;
using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

namespace GameFields.InputSettings
{
    public class GameFieldInputRoot : TowerAttackDisposableClass, IWorkable
    {
        private bool _isFightMenu;
        private bool _isEnable;

        private InputActions _inputActions; // readonly
        private IDeactivatable _endTurnButtonDeactivatable; // readonly
        private IWorkable _fightMenu; // readonly
        private IWorkable _historyMenu; // readonly
        // private Dictionary<IInputLogicObject, IInputLogic> _logics; // readonly

        private MenuInputLogic _fightMenuInputLogic; // readonly

        private IInputLogic _currentLogic;

        public bool? IsActive { get; private set; } = null;

        public GameFieldInputRoot(IDeactivatable endTurnButtonDeactivatable, IWorkable fightMenu,
            IMenuInputActivateWatcher fightMenuInputActivateWatcher, IWorkable historyMenu)
        {
            _fightMenuInputLogic = new MenuInputLogic(fightMenuInputActivateWatcher);
            _fightMenu = fightMenu;
            _historyMenu = historyMenu;
            // _logics = new Dictionary<IInputLogicObject, IInputLogic>();
            _endTurnButtonDeactivatable = endTurnButtonDeactivatable;

            _isFightMenu = false;
            _currentLogic = null;

            _inputActions = new InputActions();

            _inputActions.GameField.Esc.performed += OnEsc;
            _inputActions.GameField.H.performed += OnH;

            Deactivate();
        }

        protected override void OnDispose()
        {
            _inputActions.GameField.Enter.performed -= OnEnter;
            _inputActions.GameField.Esc.performed -= OnEsc;
            _inputActions.GameField.H.performed -= OnH;
            _inputActions.GameField.Q.performed -= OnQ;
            _inputActions.GameField.LeftArrow.performed -= OnLeftArrow;
            _inputActions.GameField.RightArrow.performed -= OnRightArrow;
            _inputActions.GameField.DownArrow.performed -= OnDownArrow;
            _inputActions.GameField.UpArrow.performed -= OnUpArrow;

            _inputActions?.Disable();
            _fightMenuInputLogic.Dispose();
            _currentLogic?.Dispose();
            // if (_logics != null)
            // {
            //     if (_logics.Count > 0)
            //     {
            //         foreach (KeyValuePair<IInputLogicObject, IInputLogic> logicPair in _logics)
            //         {
            //             logicPair.Value.Dispose();
            //         }
            //     }
            // }

            _inputActions = null;
            _endTurnButtonDeactivatable = null;
            _fightMenu = null;
            _historyMenu = null;
            // _logics = null;
            _fightMenuInputLogic = null;
            _currentLogic = null;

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

        public void ActivateFightMenu()
        {
            CheckThis();

            _isFightMenu = true;
            SetSubscribes();
            Unpause();
        }

        public void DeactivateFightMenu()
        {
            CheckThis();

            _isFightMenu = false;
            SetSubscribes();
            Unpause();
        }

        public void SetInputType(IInputLogicObject inputLogicObject)
        {
            CheckThis();

            // ClearLogics();

            // if (_logics.ContainsKey(inputLogicObject))
            // {
            //     _currentLogic = _logics[inputLogicObject];
            // }
            // else
            // {
            _currentLogic?.Dispose();

            _currentLogic = inputLogicObject switch
            {
                EndTurnProcessing => new EndTurnButtonInputLogic(_endTurnButtonDeactivatable),
                SelectMenuPlayer selectMenuPlayer => new SelectMenuPlayerInputLogic(selectMenuPlayer),
                LookCardMenuPlayer lookCardMenuPlayer => new LookCardMenuPlayerInputLogic(lookCardMenuPlayer),
                TurnProcessing => new TurnProcessingInputLogic(),
                EnemyDragAndDropImitation => new EnemyDragAndDropImitationInputLogic(),
                CardActionProcessingEnemyAI => new CardActionProcessingEnemyAIInputLogic(),
                OnBeforeEndTurnProcessing => new OnBeforeEndTurnProcessingInputLogic(),
                _ => throw new NullReferenceException($"Ошибка задания логики Input-a. Неизвестный IInputLogicObject: {inputLogicObject}")
            };

            //     _logics.Add(inputLogicObject, _currentLogic);
            // }

            // Debug.Log($"_logics.Count: {_logics.Count}");

            // if (_logics.Count > 0)
            // {
            //     int counter = 0;
            //     foreach (KeyValuePair<IInputLogicObject, IInputLogic> logic in _logics)
            //     {
            //         counter++;
            //         Debug.Log($"{counter}. {logic.Key}:::{logic.Value}");
            //     }
            // }

            SetSubscribes();
            Unpause();
        }

        private void SetSubscribes()
        {
            _inputActions.GameField.Enter.performed -= OnEnter;
            _inputActions.GameField.Q.performed -= OnQ;
            _inputActions.GameField.LeftArrow.performed -= OnLeftArrow;
            _inputActions.GameField.RightArrow.performed -= OnRightArrow;
            _inputActions.GameField.DownArrow.performed -= OnDownArrow;
            _inputActions.GameField.UpArrow.performed -= OnUpArrow;

            if (_currentLogic is IEnterPressHandler || _isFightMenu)
                _inputActions.GameField.Enter.performed += OnEnter;

            if (_currentLogic is IQPressHandler)
                _inputActions.GameField.Q.performed += OnQ;

            if (_currentLogic is ILeftArrowPressHandler)
                _inputActions.GameField.LeftArrow.performed += OnLeftArrow;

            if (_currentLogic is IRightArrowPressHandler)
                _inputActions.GameField.RightArrow.performed += OnRightArrow;

            if (_currentLogic is IDownArrowPressHandler || _isFightMenu)
                _inputActions.GameField.DownArrow.performed += OnDownArrow;

            if (_currentLogic is IUpArrowPressHandler || _isFightMenu)
                _inputActions.GameField.UpArrow.performed += OnUpArrow;

        }

        // private void ClearLogics()
        // {
        //     List<IInputLogicObject> deletableKeys = new List<IInputLogicObject>();

        //     foreach (IInputLogicObject logic in _logics.Keys)
        //     {
        //         if (logic == null)
        //         {
        //             Debug.Log($"_logics содержит null-s: {logic}");
        //             deletableKeys.Add(logic);
        //         }
        //     }

        //     if (deletableKeys.Count > 0)
        //     {
        //         foreach (IInputLogicObject logic in deletableKeys)
        //         {
        //             IInputLogic deletableLogic = _logics[logic];
        //             deletableLogic.Dispose();
        //             _logics.Remove(logic);
        //         }
        //     }
        // }

        private void Unpause()
        {
            _isEnable = true;
        }

        private void OnEnter(CallbackContext context)
        {
            //Debug.Log($"Enter pressed!: {_currentLogic}");

            if (_isFightMenu)
            {
                _fightMenuInputLogic.OnEnter();
                return;
            }

            if (_isEnable == false)
                return;

            if (_currentLogic is IEnterPressHandler enterPressHandler)
                enterPressHandler.OnEnter();
        }

        private void OnEsc(CallbackContext context)
        {
            //Debug.Log($"Esc pressed!: {_currentLogic}");

            if (_isFightMenu)
            {
                _fightMenu.Deactivate();
                return;
            }

            if (_isEnable == false)
                return;

            _fightMenu.Activate();
        }

        private void OnH(CallbackContext context)
        {
            //Debug.Log($"H pressed!: {_currentLogic}");

            //if (_historyMenu.IsActive == true)
            //{
            //    _historyMenu.Deactivate();
            //}
            //else
            //{
            //    _historyMenu.Activate();
            //}

            if (_historyMenu.IsActive == true)
            {
                _historyMenu.Deactivate();
                return;
            }

            if (_isEnable == false)
                return;

            _historyMenu.Activate();
        }

        private void OnQ(CallbackContext context)
        {
            //Debug.Log($"Q pressed!: {_currentLogic}");

            if (_isFightMenu)
                return;

            if (_isEnable == false)
                return;

            if (_currentLogic is IQPressHandler qPressHandler)
                qPressHandler.OnQ();
        }

        private void OnLeftArrow(CallbackContext context)
        {
            //Debug.Log($"LeftArrow pressed!: {_currentLogic}");

            if (_isFightMenu)
                return;

            if (_isEnable == false)
                return;

            if (_currentLogic is ILeftArrowPressHandler leftArrowPressHandler)
                leftArrowPressHandler.OnLeftArrow();
        }

        private void OnRightArrow(CallbackContext context)
        {
            //Debug.Log($"RightArrow pressed!: {_currentLogic}");

            if (_isFightMenu)
                return;

            if (_isEnable == false)
                return;

            if (_currentLogic is IRightArrowPressHandler rightArrowPressHandler)
                rightArrowPressHandler.OnRightArrow();
        }

        private void OnDownArrow(CallbackContext context)
        {
            //Debug.Log($"DownArrow pressed!: {_currentLogic}");

            if (_isFightMenu)
            {
                _fightMenuInputLogic.OnDownArrow();
                return;
            }

            if (_isEnable == false)
                return;

            if (_currentLogic is IDownArrowPressHandler downArrowPressHandler)
                downArrowPressHandler.OnDownArrow();
        }

        private void OnUpArrow(CallbackContext context)
        {
            //Debug.Log($"UpArrow pressed!: {_currentLogic}");

            if (_isFightMenu)
            {
                _fightMenuInputLogic.OnUpArrow();
                return;
            }

            if (_isEnable == false)
                return;

            if (_currentLogic is IUpArrowPressHandler upArrowPressHandler)
                upArrowPressHandler.OnUpArrow();
        }
    }
}