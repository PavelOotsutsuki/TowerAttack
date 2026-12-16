using GameFields.Persons.Discovers;
using GameFields.Persons.DrawCards;
using GameFields.Persons.Tables;
using GameFields.Persons.Towers;
using GameFields.Signals;
using Tools;
using Zenject;
using GameFields.Persons.SelectMenues;
using GameFields.Persons.EffectHandlers;
using GameFields.Persons.EnemyProcessImitations;
using GameFields.Persons.LookCardMenues;
using GameFields.Persons.ConfirmableNumbersView;
using Servers;

namespace GameFields.Persons
{
    public class EnemyAI : Person, IEnemyAIObject
    {
        private EnemyDragAndDropImitationCreator _enemyDragAndDropImitationCreator; // readonly
        private OnBeforeEndTurnProcessingCreator _onBeforeEndTurnProcessingCreator; // readonly
        private StartTurnDrawEnemyAICreator _startTurnDrawEnemyAICreator; // readonly
        private EnemySkipTurnViewCreator _enemySkipTurnViewCreator; // readonly

        private LookCardMenuEnemyAI _lookCardMenuEnemyAI;

        public EnemyAI(InteractionActivator interactionActivator, EnemyDragAndDropImitationCreator enemyDragAndDropImitationCreator, CardPlayingZone cardPlayingZone,
            Tower tower, DrawCardRoot drawCardRoot, DiscoverAI discoverImitation, StartTurnDrawEnemyAICreator startTurnDrawEnemyAICreator, SignalBus bus,
            ISelectMenuActivator attackMenu, ISelectMenuActivator choiceMenu, ISelectMenuActivator choiceMenuImitation,
            PersonEffectsHandler personEffectsHandler, LookCardMenuEnemyAI lookCardMenu, OnBeforeEndTurnProcessingCreator onBeforeEndTurnProcessingCreator,
            EnemySkipTurnViewCreator enemySkipTurnViewCreator, INumbersStateWatcher numbersStateWatcher, LastSelectedNumbersWatcher lastSelectedNumbersWatcher,
            PersonEffectKeeper personEffectKeeper, TurnToken turnToken, FightProcessDBManager fightProcessDBManager) :
            base(cardPlayingZone, drawCardRoot, tower, discoverImitation, bus,
                attackMenu, interactionActivator, choiceMenu, choiceMenuImitation, personEffectsHandler,
                lookCardMenu, numbersStateWatcher, lastSelectedNumbersWatcher, personEffectKeeper, turnToken, fightProcessDBManager)
        {
            _enemyDragAndDropImitationCreator = enemyDragAndDropImitationCreator;
            _onBeforeEndTurnProcessingCreator = onBeforeEndTurnProcessingCreator;
            _startTurnDrawEnemyAICreator = startTurnDrawEnemyAICreator;
            _enemySkipTurnViewCreator = enemySkipTurnViewCreator;
            _lookCardMenuEnemyAI = lookCardMenu;

            Bus.Subscribe<PushStepSignalEnemyAI>(StartAttack);
        }

        protected override void OnDispose()
        {
            Bus.Unsubscribe<PushStepSignalEnemyAI>(StartAttack);
            _enemyDragAndDropImitationCreator.Dispose();
            _onBeforeEndTurnProcessingCreator.Dispose();
            _startTurnDrawEnemyAICreator.Dispose();
            _enemySkipTurnViewCreator.Dispose();
            _lookCardMenuEnemyAI.Dispose();

            _enemyDragAndDropImitationCreator = null;
            _onBeforeEndTurnProcessingCreator = null;
            _startTurnDrawEnemyAICreator = null;
            _enemySkipTurnViewCreator = null;
            _lookCardMenuEnemyAI = null;

            base.OnDispose();
        }

        public override void StartAction(ICompletable completable)
        {
            PushStep(new CardActionProcessingEnemyAI(InteractionActivator, completable, Token));
        }

        private void StartAttack(PushStepSignalEnemyAI signal)
        {
            StartAction(signal.Completable);
        }

        protected override void InitCommonSteps()
        {
            PushStep(_onBeforeEndTurnProcessingCreator.Create(Token));
            PushStep(_enemyDragAndDropImitationCreator.Create(Token));
            PushStep(_startTurnDrawEnemyAICreator.Create(Token));
        }

        protected override void InitSkipSteps()
        {
            PushStep(_enemySkipTurnViewCreator.Create(Token));
        }
    }
}