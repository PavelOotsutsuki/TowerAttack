using System.Threading;
using GameFields.Persons.EffectHandlers;
using GameFields.Persons.Hands;
using Tools;

namespace GameFields.Persons.EnemyProcessImitations
{
    public class EnemyDragAndDropImitationCreator : TowerAttackDisposableClass
    {
        private CardDragAndDropImitationActions _cardImitationActions; // readonly
        private EnemyDragAndDropImitationData _data; // readonly
        private InteractionActivator _interactionActivator; // readonly
        private SkipTurnChecker _skipTurnChecker; // readonly
        private IDrawnCardWatcher _drawnCardWatcher; // readonly
        private Hand _hand; // readonly
        private IAIThinkLogic _mainAIThinkLogic; // readonly
        private GnomeEffectHandler _gnomeEffectHandler; // readonly

        public EnemyDragAndDropImitationCreator(CardDragAndDropImitationActions cardImitationActions, EnemyDragAndDropImitationData data,
            InteractionActivator interactionActivator, SkipTurnChecker skipTurnChecker, IDrawnCardWatcher drawnCardWatcher, Hand hand,
            IAIThinkLogic mainAIThinkLogic, GnomeEffectHandler gnomeEffectHandler)
        {
            _cardImitationActions = cardImitationActions;
            _data = data;
            _interactionActivator = interactionActivator;
            _skipTurnChecker = skipTurnChecker;
            _drawnCardWatcher = drawnCardWatcher;
            _hand = hand;
            _mainAIThinkLogic = mainAIThinkLogic;
            _gnomeEffectHandler = gnomeEffectHandler;
        }

        protected override void OnDispose()
        {
            _cardImitationActions.Dispose();
            _skipTurnChecker.Dispose();
            _mainAIThinkLogic.Dispose();

            _cardImitationActions = null;
            _data = null;
            _interactionActivator = null;
            _skipTurnChecker = null;
            _drawnCardWatcher = null;
            _hand = null;
            _mainAIThinkLogic = null;
            _gnomeEffectHandler = null;

            base.OnDispose();
        }

        internal EnemyDragAndDropImitation Create(CancellationToken turnToken)
        {
            CheckThis();

            return new EnemyDragAndDropImitation(
                _cardImitationActions, _data, _interactionActivator, _skipTurnChecker, _drawnCardWatcher, _hand, _mainAIThinkLogic, _gnomeEffectHandler, turnToken
            );
        }
    }
}