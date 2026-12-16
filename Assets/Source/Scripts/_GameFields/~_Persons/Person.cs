using System;
using System.Collections.Generic;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons.Discovers;
using GameFields.Persons.DrawCards;
using GameFields.Persons.Tables;
using GameFields.Persons.Towers;
using Tools;
using Zenject;
using GameFields.Persons.SelectMenues;
using GameFields.Persons.EffectHandlers;
using GameFields.Persons.LookCardMenues;
using Cards.Effects;
using Cards.Views;
using GameFields.Persons.ConfirmableNumbersView;
using System.Threading;
using Servers;

namespace GameFields.Persons
{
    public abstract class Person : TowerAttackDisposableClass, ITurnStep, IDrawCardManager, IPersonObject
    {
        private CardPlayingZone _playingZone; // readonly
        private DrawCardRoot _drawCardRoot; // readonly
        // private Tower _tower; // readonly
        private Stack<PersonStep> _personSteps; // readonly
        private Discover _discover; // readonly
        // private Hand _hand; // readonly
        private ISelectMenuActivator _attackMenu; // readonly
        private ISelectMenuActivator _choiceMenu; // readonly
        private ISelectMenuActivator _choiceMenuImitation; // readonly
        private ILookCardMenu _lookCardMenu; // readonly
        // private IBoomTower _boomTower; // readonly
        private ICardNumberKeeper _cardNumberKeeper; // readonly
        //private readonly SkipTurnView _skipTurnView;
        private INumbersStateWatcher _numbersStateWatcher; // readonly
        private LastSelectedNumbersWatcher _lastSelectedNumbersWatcher; // readonly
        private PersonEffectKeeper _personEffectKeeper; // readonly
        private PersonEffectsHandler _personEffectsHandler; // readonly
        private TurnToken _turnToken; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly
        //private readonly PersonStep _lastStep;

        //protected readonly PersonStep TurnProcess;
        //protected readonly StartTurnDraw StartTurnDraw;

        protected SignalBus Bus; // readonly
        protected InteractionActivator InteractionActivator; // readonly

        //private CancellationTokenSource CurrentTurnTokenSource;
        private PersonStep _currentStep;

        protected Person(CardPlayingZone playingZone, DrawCardRoot drawCardRoot, Tower tower,
            /*StartTurnDraw startTurnDraw,*/ Discover discover, SignalBus bus, /*PersonStep lastStep,*/
            /*Hand hand,*/ ISelectMenuActivator attackMenu, InteractionActivator gameFieldObjectsActivator,
            ISelectMenuActivator choiceMenu, ISelectMenuActivator choiceMenuImitation, PersonEffectsHandler personEffectsHandler,
            ILookCardMenu lookCardMenu, /*SkipTurnView skipTurnView,*/ INumbersStateWatcher numbersStateWatcher,
            LastSelectedNumbersWatcher lastSelectedNumbersWatcher, PersonEffectKeeper personEffectKeeper, TurnToken turnToken,
            FightProcessDBManager fightProcessDBManager)
        {
            // _hand = hand;
            Bus = bus;
            _playingZone = playingZone;
            // _tower = tower;
            // _boomTower = tower;
            _cardNumberKeeper = tower;
            _drawCardRoot = drawCardRoot;
            //StartTurnDraw = startTurnDraw;
            //TurnProcess = turnProcess;
            _discover = discover;
            _attackMenu = attackMenu;
            _choiceMenu = choiceMenu;
            _choiceMenuImitation = choiceMenuImitation;
            _lookCardMenu = lookCardMenu;
            //_loseActions = loseActions;
            //_skipTurnView = skipTurnView;
            _numbersStateWatcher = numbersStateWatcher;
            _lastSelectedNumbersWatcher = lastSelectedNumbersWatcher;
            _personEffectKeeper = personEffectKeeper;
            //_lastStep = lastStep;
            InteractionActivator = gameFieldObjectsActivator;

            _personEffectsHandler = personEffectsHandler;
            _turnToken = turnToken;
            _fightProcessDBManager = fightProcessDBManager;

            _personSteps = new Stack<PersonStep>();
        }

        protected override void OnDispose()
        {
            _personEffectKeeper.Dispose();

            if (_personSteps.Count > 0)
            {
                foreach (PersonStep personStep in _personSteps)
                {
                    personStep.Dispose();
                }
            }

            _currentStep?.Dispose();

            _playingZone = null;
            _drawCardRoot = null;
            _personSteps = null;
            _discover = null;
            _attackMenu = null;
            _choiceMenu = null;
            _choiceMenuImitation = null;
            _lookCardMenu = null;
            _cardNumberKeeper = null;
            _numbersStateWatcher = null;
            _lastSelectedNumbersWatcher = null;
            _personEffectKeeper = null;
            _personEffectsHandler = null;
            _turnToken = null;
            _fightProcessDBManager = null;
            Bus = null;
            InteractionActivator = null;
            _currentStep = null;

            base.OnDispose();
        }

        public ICardEffectConfig LastEffect { get { CheckThis(); return _personEffectKeeper.LastEffect; } }
        //public IReadOnlyPersonEffect LastPersonEffect { get; private set; }
        public bool IsComplete { get; private set; }
        //public PersonEffectsHandler PersonEffectsHandler => _personEffectsHandler;
        public bool IsDoubleEffect { get { CheckThis(); return _personEffectsHandler.DoubleEffectHandler.IsActive; } }
        public bool TryUseScarecrowEffect { get { CheckThis(); return _personEffectsHandler.ScarecrowEffectHandler.TryUse(); } }
        public bool IsWiseEffectActive { get { CheckThis(); return _personEffectsHandler.WiseMonkEffectHandler.IsActive; } }

        public IEnumerable<int> FreeNumbers { get { CheckThis(); return _numbersStateWatcher.FreeNumbers; } }
        public IEnumerable<int> CheckedNumbers { get { CheckThis(); return _numbersStateWatcher.CheckedNumbers; } }
        public IEnumerable<int> LastSelectedNumbers { get { CheckThis(); return _lastSelectedNumbersWatcher.LastSelectedNumbers; } }
        public int BrothersCounter { get { CheckThis(); return _personEffectsHandler.BrothersEffectHandler.ExtraCount; } }

        protected CancellationToken Token => _turnToken.Token;

        private bool? IsPlayersAction => this is IPlayerObject ? true : this is IEnemyAIObject ? false : null;

        public void StartStep()
        {
            CheckThis();
            //if (_turnToken.HasSource != false)
            //    throw new Exception("StartStep должен начинаться с пустого CancellationToken-а!!!");

            IsComplete = false;
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, null, "START", "TURN");

            _personSteps.Clear();

            //_hand.OnStartTurn();
            //OnStartStep();

            if (_personEffectsHandler.SkipTurnEffectHandler.IsActive)
            {
                _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, null, "SKIP", "TURN");
                InitSkipSteps();
            }
            else
            {
                InitCommonSteps();
            }

            _personEffectsHandler.OnStartTurn();
            _currentStep = _personSteps.Pop();

            ProcessingTurn().Forget();
        }

        //protected void AddStartTurnDrawStep()
        //{
        //    PushStep(StartTurnDraw);
        //    //_personEffectsHandler.OnStartTurn();
        //}

        public void FinishTurn()
        {
            CheckThis();
            //_hand.OnFinishTurn();
            //_personEffectsHandler.OnEndTurn();

            //IReadOnlyList<Card> discardedCards = _playingZone.DiscardCards();
            _playingZone.DiscardCards();
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, null, "END", "TURN");


            //if (discardedCards.Count > 0)
            //    Bus.Fire(new DiscardCardsSignal(discardedCards));
        }

        public void DiscoverCards(IReadOnlyList<IDiscoverable> cards, string activateMessage, DiscoverResult discoverResult)
        {
            CheckThis();

            if (cards is null)
            {
                return;
            }

            if (cards.Count > _discover.MaxSeats)
            {
                throw new Exception("Пытаемся закинуть в discover больше карт чем можем");
            }

            DiscoverActivateData discoverActivateData = new DiscoverActivateData(cards, activateMessage, discoverResult);

            _discover.Activate(discoverActivateData);
        }

        public void LookCards(LookCardMenuActivateData activateData, Action callback = null)
        {
            CheckThis();

            _lookCardMenu.Activate(activateData);

            WaitingToInvoke(_lookCardMenu, callback).Forget();
        }

        public void AttackActivate(int countNumbers = 1, Action callback = null, RestrictionType? restrictionType = null)
        {
            CheckThis();

            ActivateSelectMenu(_attackMenu, countNumbers, callback, restrictionType);
        }

        public void ChoiceActivate(int countNumbers, Action callback = null, RestrictionType? restrictionType = null)
        {
            CheckThis();

            ActivateSelectMenu(_choiceMenu, countNumbers, callback, restrictionType);
        }

        public void ChoiceImitationActivate(int countNumbers, Action callback = null, RestrictionType? restrictionType = null)
        {
            CheckThis();

            ActivateSelectMenu(_choiceMenuImitation, countNumbers, callback, restrictionType);
        }

        public bool IsSuccessChoiceTowerNumber(int number)
        {
            CheckThis();

            return _cardNumberKeeper.Card.IsSuccessChoice(number);
        }

        private void ActivateSelectMenu(ISelectMenuActivator selectMenu, int countNumbers, Action callback, RestrictionType? restrictionType)
        {
            SelectMenuActivateData data = new SelectMenuActivateData(countNumbers, restrictionType);

            selectMenu.Activate(data);

            if (callback != null)
                WaitingToInvoke(selectMenu, callback).Forget();
        }

        private async UniTask WaitingToInvoke(ICompletable completable, Action callback)
        {
            await UniTask.WaitUntil(() => completable.IsComplete, cancellationToken: Token);

            callback?.Invoke();
        }

        //public void AttackDeactivate()
        //{
        //    _attackMenu.Deactivate();
        //}

        //protected abstract void OnStartStep();

        private protected void PushStep(PersonStep turnStep) => _personSteps.Push(turnStep);

        protected abstract void InitCommonSteps();
        protected abstract void InitSkipSteps();
        //{
        //    PushStep(_skipTurnView);
        //}
        //{
        //    EnqueueStep(_startTurnDraw);
        //    EnqueueStep(_turnProcess);
        //    EnqueueStep(_cardEffectProcessing);
        //}

        private async UniTask ProcessingTurn()
        {
            while (IsComplete == false)
            {
                _currentStep.StartStep();
                //Debug.Log(_currentStep.ToString() + ": " + this.ToString());
                await UniTask.WaitUntil(() => _currentStep.IsComplete, cancellationToken: Token);

                _currentStep?.Dispose();
                NextStep();
            }
        }

        private void NextStep()
        {
            //if (_hand.CountCards == 0)
            //{
            //    _personSteps.Clear();
            //    _currentStep = _lastStep;
            //    return;
            //}

            if (_personSteps.Count > 0)
            {
                _currentStep = _personSteps.Pop();
            }
            else
            {
                IsComplete = true;
            }
        }

        //public void StartEffect(Effect effect, CardEffectConfig effectData)
        public void StartEffect(PersonEffect personEffect, bool isRememberEffect = true)
        {
            CheckThis();

            if (isRememberEffect)
                _personEffectKeeper.SetLastPersonEffect(personEffect);

            //Debug.Log("StartEffect");
            StartAction(personEffect.Effect);

            _playingZone.SeatCard(personEffect);
        }

        public abstract void StartAction(ICompletable completable);

        //public void StartEffect(Effect effect)
        //{
        //    CardEffectProcessing.SetEffect(effect);

        //    if (TurnProcess is TurnProcessing)
        //    {
        //        ((TurnProcessing)TurnProcess).Completed();
        //    }
        //}

        //private void SetCardEffectProcess(StartEffectSignal signal)
        //{
        //    CardEffectProcessing.SetEffect(signal.Effect);

        //    if (TurnProcess is TurnProcessing)
        //    {
        //        ((TurnProcessing)TurnProcess).Completed();
        //    }
        //}

        List<Card> IDrawCardManager.DrawCards(int countCards, CancellationToken token, Action callback)
        {
            CheckThis();

            return _drawCardRoot.DrawCards(countCards, token, callback);
        }

        int IDrawCardManager.DrawCard(Card card, CancellationToken token, Action callback, int indexAdd)
        {
            CheckThis();

            return _drawCardRoot.DrawCard(card, token, callback, indexAdd);
        }

        //bool ITowerTransitCheck.IsFill => _tower.HasFreeSeat == false;

        //void ITowerTransitSet.Set(Card card)
        //{
        //    _tower.SeatCard(card);
        //}

        //bool IHandTransitTryGet.TryGet(Card card)
        //{
        //    return _hand.TryTakeAwayCard(card);
        //}

        //void IHandTransitSet.Set(Card card)
        //{
        //    _hand.SeatCard(card);
        //}

        //Card IHandTransitGetLast.Get()
        //{
        //    return _hand.GetLastCard();
        //}

        //List<Card> IHandTransitGetAll.Get()
        //{
        //    List<Card> cards;

        //    if (_hand.TryTakeAwayAllCards(out cards) == false)
        //    {
        //        cards = null;
        //    }

        //    return cards;
        //}

        public void ActivateJusticeBullEffect()
        {
            CheckThis();

            _personEffectsHandler.JusticeBullEffectHandler.Activate();
        }

        public void ActivateSkipTurns(Card card)
        {
            CheckThis();

            _personEffectsHandler.SkipTurnEffectHandler.Activate(card);
        }

        public bool TryActivateGnomeEffect(out int countTurns)
        {
            CheckThis();

            return _personEffectsHandler.GnomeEffectCounter.TryActivate(out countTurns);
        }

        public void UpgradeBrothers(int increaseValue)
        {
            CheckThis();

            _personEffectsHandler.BrothersEffectHandler.Upgrade(increaseValue);
        }

        public void ActivateDoubleEffect(Card card)
        {
            CheckThis();

            _personEffectsHandler.DoubleEffectHandler.Activate(card);
        }

        public void AddCurse(Card card)
        {
            CheckThis();

            _personEffectsHandler.CurseEffectHandler.Activate(card);
        }

        public void AddCurse(int countTurns)
        {
            CheckThis();

            _personEffectsHandler.CurseEffectHandler.Activate(countTurns);
        }

        public void ActivateSlimeEffect(Card card)
        {
            CheckThis();

            _personEffectsHandler.SlimeEffectHandler.Activate(card);
        }

        //public abstract void ActivateSharpSnakeEffect(Action callback);

        public void ActivateFireDraw(Card card)
        {
            CheckThis();

            _personEffectsHandler.FireEffectHandler.Activate(card);
        }

        public void ActivateFatesInevitability(Card card, int countTurns)
        {
            CheckThis();

            _personEffectsHandler.FatesInevitabilityHandler.Activate(card, countTurns);
        }

        public void ActivateScarecrowEffect(int countTurns, Card card)
        {
            CheckThis();

            _personEffectsHandler.ScarecrowEffectHandler.Activate(countTurns, card);
        }

        public void ActivateWiseMonkEffect(Card card)
        {
            CheckThis();

            _personEffectsHandler.WiseMonkEffectHandler.Activate(card);
        }

        public void ActivateFalsePrinceEffect(CallbackHandler callbackHandler)
        {
            CheckThis();

            _personEffectsHandler.FalsePrinceEffectHandler.Activate(callbackHandler);
        }

        public void ActivateFallenGuardianEffect()
        {
            CheckThis();

            _personEffectsHandler.FallenGuardianEffectHandler.Activate();
        }

        //public void DeactivateSlimeEffect()
        //{

        //}
    }
}