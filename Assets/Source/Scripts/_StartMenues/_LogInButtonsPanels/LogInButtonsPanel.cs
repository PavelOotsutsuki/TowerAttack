using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using Cysharp.Threading.Tasks;
using Menues;
using Servers;
using Tools.Loads;
using Tools.UI;
using Tools.UI.Extendeds;
using Tools.Utils;
using UnityEngine;
using Zenject;
using static TMPro.TMP_InputField;

namespace StartMenues.LogInButtonsPanels
{
    public class LogInButtonsPanel : CustomFocusMenuButtonsPanel
    {
        [SerializeField] private ExtendedTMP_InputField _loginIF;
        [SerializeField] private ExtendedTMP_InputField _passwordIF;
        [SerializeField] private ConfirmableFocusableButton _logInButton;
        [SerializeField] private ConfirmableFocusableButton _registraitionButton;
        [SerializeField] private ConfirmableFocusableButton _exitButton;
        [SerializeField] private Label _errorLabel;

        private LoadRoot _loadRoot;
        private DBRoot _dBRoot;

        private CancellationToken _menuParentToken;
        private CancellationTokenSource _tokenSource;
        private Action _switchOnMainPanel;
        private LogInButtonsPanelSelectHandler _selectHandler;

        [Inject]
        public void Construct(LoadRoot loadRoot, DBRoot dBRoot)
        {
            _loadRoot = loadRoot;
            _dBRoot = dBRoot;
        }

        public void Init(Action switchOnMainPanel, Action onRegistraitionButtonClick, CancellationToken menuParentToken)
        {
            _switchOnMainPanel = switchOnMainPanel;
            _menuParentToken = menuParentToken;
            _errorLabel.Init();

            _selectHandler = new LogInButtonsPanelSelectHandler(_loginIF, _passwordIF, _logInButton, _registraitionButton, _exitButton);

            List<ConfirmableFocusableButton> focusableButtons = new List<ConfirmableFocusableButton>()
            {
                _logInButton,
                _registraitionButton,
                _exitButton
            };

            base.Init(_selectHandler, focusableButtons);

            _logInButton.Init(this, OnLogIn);
            _registraitionButton.Init(this, onRegistraitionButtonClick);
            _exitButton.Init(this, Utils.Quit);

            _passwordIF.inputType = InputType.Password;
            _errorLabel.gameObject.SetActive(false);
        }

        protected override void OnBeforeDestroy()
        {
            Utils.DestroyCTS(ref _tokenSource);
            _selectHandler.Dispose();

            _loginIF = null;
            _passwordIF = null;
            _logInButton = null;
            _registraitionButton = null;
            _exitButton = null;
            _errorLabel = null;
            _loadRoot = null;
            _dBRoot = null;
            _switchOnMainPanel = null;
            _selectHandler = null;

            base.OnBeforeDestroy();
        }

        private void OnLogIn()
        {
            CheckThis();

            _errorLabel.gameObject.SetActive(false);
            Utils.DestroyCTS(ref _tokenSource);
            _tokenSource = CancellationTokenSource.CreateLinkedTokenSource(_menuParentToken);
            _tokenSource.CancelAfterSlim(TimeSpan.FromSeconds(15));
            CancellationToken token = _tokenSource.Token;

            LogInProcessing(token).Forget();
        }

        private async UniTask LogInProcessing(CancellationToken token)
        {
            LoadSession loadSession = new LoadSession();

            try
            {
                CheckInputData();

                _loadRoot.AddSession(loadSession);

                await _dBRoot.LogInUser(_loginIF.text.Trim(), _passwordIF.text, token);
                await UniTask.Delay(1000, cancellationToken: token);

                loadSession.Complete();

                _switchOnMainPanel.Invoke();
            }
            catch (Exception ex)
            {
                Debug.Log($"Ошибка {nameof(LogInButtonsPanel)}-->{nameof(LogInProcessing)}: {ex.Message}");
                _logInButton.Deactivate();
                _logInButton.Activate();
                _errorLabel.gameObject.SetActive(true);
                _errorLabel.SetText(ex.Message);
                loadSession.Complete();
                _tokenSource.Cancel();
            }
        }

        private void CheckInputData()
        {
            CheckLogin();
            CheckPassword();
        }

        private void CheckLogin()
        {
            string login = _loginIF.text;

            if (login == "")
                throw new Exception("Логин не может быть пустым!");

            if (Regex.IsMatch(login, @"^[a-zA-Z][a-zA-Z0-9_]{3,20}$") == false)
                throw new Exception("Логин должен начинаться с буквы, иметь в себе только латинские буквы, цифры и _, не менее 3 символов и не более 20");
        }

        private void CheckPassword()
        {
            string password = _passwordIF.text;

            if (password.Length < 3)
                throw new Exception("Пароль не может быть меньше 3 символов!");
            //if (login == "")
            //    errMsg.Append("Логин не может быть пустым!");

            //if (Regex.IsMatch(login, @"^[a-zA-Z][a-zA-Z0-9_]{3,20}$") == false)
            //    errMsg.Append("Логин должен начинаться с буквы, иметь в себе только латинские буквы, цифры и _, не менее 3 символов и не более 20");
        }
    }
}