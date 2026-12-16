using GameFields.Persons.Discovers;
using GameFields.Persons.Tables;
using GameFields.Persons.Towers;
using GameFields.Persons.DrawCards;
using Zenject;
using Tools;
using GameFields.Signals;
using GameFields.Persons.SelectMenues;
using GameFields.Persons.EffectHandlers;
using GameFields.Persons.LookCardMenues;
using GameFields.Persons.ConfirmableNumbersView;
using Servers;

namespace GameFields.Persons
{
    public class Player : Person, IPlayerObject
    {
        //private readonly IActivatable _gameFieldObjectsActivator;
        // private readonly IHandBlockable _handBlockable;
        // private readonly ISelectMenuActivator _attackMenu;

        private StartTurnDrawPlayerCreator _startTurnDrawPlayerCreator; // readonly
        private TurnProcessingCreator _turnProcessingCreator; // readonly
        private StartPlayerTurnViewCreator _startPlayerTurnViewCreator; // readonly
        private EndTurnProcessingCreator _endTurnProcessingCreator; // readonly
        private PlayerSkipTurnViewCreator _playerSkipTurnViewCreator; // readonly

        // private readonly InformationLabel _informationLabel;

        private TurnProcessing _currentTurnProcessing;

        public Player(InteractionActivator interactionActivator, /*HandPlayer hand,*/ CardPlayingZone cardPlayingZone, Tower tower,
            DiscoverPlayer discover, DrawCardRoot drawCardRoot, StartTurnDrawPlayerCreator startTurnDrawPlayerCreator, TurnProcessingCreator turnProcessingCreator,
            SignalBus bus, StartPlayerTurnViewCreator startPlayerTurnViewCreator, ISelectMenuActivator attackMenu, EndTurnProcessingCreator endTurnProcessingCreator,
            ISelectMenuActivator choiceMenu, ISelectMenuActivator choiceMenuImitation, PersonEffectsHandler personEffectsHandler,
            /*InformationLabel informationLabel,*/ LookCardMenuPlayer lookCardMenuPlayer, PlayerSkipTurnViewCreator playerSkipTurnViewCreator,
            INumbersStateWatcher numbersStateWatcher, LastSelectedNumbersWatcher lastSelectedNumbersWatcher,
            PersonEffectKeeper personEffectKeeper, /*CancellationToken fightToken,*/ TurnToken turnToken,
            FightProcessDBManager fightProcessDBManager) :
            base(cardPlayingZone, drawCardRoot, tower, discover, bus, attackMenu, interactionActivator,
                choiceMenu, choiceMenuImitation, personEffectsHandler, lookCardMenuPlayer, numbersStateWatcher,
                lastSelectedNumbersWatcher, personEffectKeeper, turnToken, fightProcessDBManager)
        {
            _startTurnDrawPlayerCreator = startTurnDrawPlayerCreator;
            _startPlayerTurnViewCreator = startPlayerTurnViewCreator;
            _endTurnProcessingCreator = endTurnProcessingCreator;
            _playerSkipTurnViewCreator = playerSkipTurnViewCreator;
            //_gameFieldObjectsActivator = gameFieldObjectsActivator;
            // _handBlockable = hand;
            // _attackMenu = attackMenu;
            _turnProcessingCreator = turnProcessingCreator;

            // _informationLabel = informationLabel;

            Bus.Subscribe<PushStepSignalPlayer>(StartAttack);
        }

        protected override void OnDispose()
        {
            Bus.Unsubscribe<PushStepSignalPlayer>(StartAttack);
            _startTurnDrawPlayerCreator.Dispose();
            _turnProcessingCreator.Dispose();
            _startPlayerTurnViewCreator.Dispose();
            _endTurnProcessingCreator.Dispose();
            _playerSkipTurnViewCreator.Dispose();
                    
            _startTurnDrawPlayerCreator = null;
            _turnProcessingCreator = null;
            _startPlayerTurnViewCreator = null;
            _endTurnProcessingCreator = null;
            _playerSkipTurnViewCreator = null;
            _currentTurnProcessing = null;

            base.OnDispose();
        }

        public override void StartAction(ICompletable completable)
        {
            CheckThis();

            PushStep(new CardActionProcessingPlayer(InteractionActivator, completable, Token));

            _currentTurnProcessing.Completed();
        }

        protected override void InitCommonSteps()
        {
            PushStep(_endTurnProcessingCreator.Create(Token));

            _currentTurnProcessing = _turnProcessingCreator.Create(Token);

            PushStep(_currentTurnProcessing);
            PushStep(_startTurnDrawPlayerCreator.Create(Token));

            //AddStartTurnDrawStep();
            //PushStep(StartTurnDraw);
            PushStep(_startPlayerTurnViewCreator.Create(Token));
        }

        protected override void InitSkipSteps()
        {
            PushStep(_playerSkipTurnViewCreator.Create(Token));
        }

        private void StartAttack(PushStepSignalPlayer signal)
        {
            //PushStep(new CardAttackProcessingPlayer(InteractionActivator, signal.Completable));
            StartAction(signal.Completable);
            //PushStep(new CardActionProcessingPlayer(InteractionActivator, signal.Completable));

            //_turnProcessing.Completed();
        }
    }
}