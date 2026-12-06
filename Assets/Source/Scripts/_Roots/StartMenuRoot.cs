using System;
using System.Collections.Generic;
using Cards.Views.BigCardViews.Capabilities;
using Sounds;
using StartMenues;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using Zenject;

namespace Roots
{
    public class StartMenuRoot : LocalRoot, IActivatable, IReactivatable<StartMenuButtonsPanelRootReactivateData>
    {
        [SerializeField] private StartMenuLoadActions _startMenuLoadActions;

        private BackgroundSoundConfig _backgroundSoundConfig;
        private ForegroundSoundConfig _foregroundSoundConfig;
        private CardCapabilityDescription _cardCapabilityDescription;

        [Inject]
        private void Construct(BackgroundSoundConfig backgroundSoundConfig, ForegroundSoundConfig foregroundSoundConfig,
            CardCapabilityDescription cardCapabilityDescription, StartMenuCTSHolder startMenuCTSHolder)
        {
            _backgroundSoundConfig = backgroundSoundConfig;
            _foregroundSoundConfig = foregroundSoundConfig;
            _cardCapabilityDescription = cardCapabilityDescription;

            SetToken(startMenuCTSHolder);
        }

        public void Init(Action<int> onPlayClick)
        {
            base.Init();

            _startMenuLoadActions.Init(_backgroundSoundConfig, _foregroundSoundConfig, _cardCapabilityDescription,
                onPlayClick, this.Token);
        }

        protected override void OnBeforeDestroy()
        {
            _startMenuLoadActions = null;
            _backgroundSoundConfig = null;
            _foregroundSoundConfig = null;
            _cardCapabilityDescription = null;

            base.OnBeforeDestroy();
        }

        public override void Activate()
        {
            CheckThis();

            _startMenuLoadActions.Activate();
        }

        public void Reactivate(StartMenuButtonsPanelRootReactivateData reactivateDataInvoker)
        {
            CheckThis();

            _startMenuLoadActions.Reactivate(reactivateDataInvoker);
        }

        public override void ActivateInputSystem()
        {
            CheckThis();

            _startMenuLoadActions.InputRoot.Activate();
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(StartMenuRoot))]
        public override List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineStartMenuLoadActions()
            };

            list.AddRange(base.DefineAllComponents());

            return list;
        }

        [ContextMenu(nameof(DefineStartMenuLoadActions))]
        private ComponentAttachInfo DefineStartMenuLoadActions()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _startMenuLoadActions, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}