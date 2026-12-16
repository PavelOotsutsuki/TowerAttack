using System;
using System.Collections.Generic;
using System.Threading;
using GameFields.Persons;
using Menues;
using Tools;
using Tools.UI;
using Tools.Utils;
using UnityEngine;

namespace GameFields.FightMenues
{
    public class FightMenuMainButtonsPanel : CustomFocusMenuButtonsPanel
    {
        [SerializeField] private ConfirmableFocusableButton _resumeButton;
        [SerializeField] private ConfirmableFocusableButton _rulesButton;
        [SerializeField] private ConfirmableFocusableButton _settingsButton;
        [SerializeField] private ConfirmableFocusableButton _capitulateButton;
        [SerializeField] private ConfirmableFocusableButton _exitButton;

        private MainButtonsPanelSelectHandler _mainButtonsPanelSelectHandler;

        public void Init(LoseActions playerLoseActions, IDeactivatable fightMenuDeactivator, Action onSettingsButtonClick,
            Action onRulesButtonClick, CancellationToken fightToken)
        {
            List<ConfirmableFocusableButton> focusableButtons = new List<ConfirmableFocusableButton>()
            {
                _resumeButton,
                _rulesButton,
                _settingsButton,
                _capitulateButton,
                _exitButton
            };

            _mainButtonsPanelSelectHandler = new MainButtonsPanelSelectHandler(focusableButtons);
            ISelectHandler selectHandler = _mainButtonsPanelSelectHandler;
            base.Init(selectHandler, focusableButtons);

            _resumeButton.Init(this, () => fightMenuDeactivator.Deactivate());
            _rulesButton.Init(this, onRulesButtonClick);
            _settingsButton.Init(this, onSettingsButtonClick);
            _capitulateButton.Init(this, () =>
            {
                fightMenuDeactivator.Deactivate();
                playerLoseActions.Activate(new CancellationTokenData(fightToken));
            });
            _exitButton.Init(this, Utils.Quit);
        }

        protected override void OnBeforeDestroy()
        {
            _mainButtonsPanelSelectHandler.Dispose();

            _resumeButton = null;
            _rulesButton = null;
            _settingsButton = null;
            _capitulateButton = null;
            _exitButton = null;
            _mainButtonsPanelSelectHandler = null;

            base.OnBeforeDestroy();
        }
    }
}