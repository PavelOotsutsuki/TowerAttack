using System;
using System.Collections;
using System.Collections.Generic;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons.Discovers;
using GameFields.Persons.DrawCards;
using GameFields.Persons.Hands;
using GameFields.Persons.Tables;
using GameFields.Persons.Towers;
using Tools;
using UnityEngine;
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
    public abstract class Person : ITurnStep, IDrawCardManager, IPersonObject, IDisposable
    {
        private CardPlayingZone _playingZone; // readonly
        private DrawCardRoot _drawCardRoot; // readonly
        private Tower _tower; // readonly
        private Stack<PersonStep> _personSteps; // readonly
        private Discover _discover; // readonly
        private Hand _hand; // readonly
        private ISelectMenuActivator _attackMenu; // readonly
        private ISelectMenuActivator _choiceMenu; // readonly
        private ISelectMenuActivator _choiceMenuImitation; // readonly
        private ILookCardMenu _lookCardMenu; // readonly
        private IBoomTower _boomTower; // readonly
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

        private bool _isDisposedParent = false;

        protected Person(CardPlayingZone playingZone, DrawCardRoot drawCardRoot, Tower tower,
            /*StartTurnDraw startTurnDraw,*/ Discover discover, SignalBus bus, /*PersonStep lastStep,*/
            Hand hand, ISelectMenuActivator attackMenu, InteractionActivator gameFieldObjectsActivator,
            ISelectMenuActivator choiceMenu, ISelectMenuActivator choiceMenuImitation, PersonEffectsHandler personEffectsHandler,
            ILookCardMenu lookCardMenu, /*SkipTurnView skipTurnView,*/ INumbersStateWatcher numbersStateWatcher,
            LastSelectedNumbersWatcher lastSelectedNumbersWatcher, PersonEffectKeeper personEffectKeeper, TurnToken turnToken,
            FightProcessDBManager fightProcessDBManager)
        {
            _hand = hand;
            Bus = bus;
            _playingZone = playingZone;
            _tower = tower;
            _boomTower = tower;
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
            //CurrentTurnTokenSource = null;

            _personSteps = new Stack<PersonStep>();

            //Bus.Subscribe<StartEffectSignal>(SetCardEffectProcess);
        }

        public virtual void Dispose()
        {
            if (_isDisposedParent)
            {
                Debug.LogError($"Лишний Dispose() Person-а");
                return;
            }

            _isDisposedParent = true;
            _personSteps.Clear();
            _currentStep = null;

            // _playingZone = null;
            // _drawCardRoot = null;
            // _tower = null;
            // _personSteps = null;
            // _discover = null;
            // _hand = null;
            // _attackMenu = null;
            // _choiceMenu = null;
            // _choiceMenuImitation = null;
            // _lookCardMenu = null;
            // _boomTower = null;
            // _cardNumberKeeper = null;
            // _numbersStateWatcher = null;
            // _lastSelectedNumbersWatcher = null;

            // _personEffectKeeper.Dispose();
            // _personEffectKeeper = null;
            // _personEffectsHandler = null;
            // _turnToken = null;

            Debug.Log($"Dispose: Person()");
        }

        ~Person()
        {
            Debug.Log($"Destructor: Person");
            //Bus.Unsubscribe<StartEffectSignal>(SetCardEffectProcess);
        }

        public ICardEffectConfig LastEffect => _personEffectKeeper.LastEffect;
        //public IReadOnlyPersonEffect LastPersonEffect { get; private set; }
        public bool IsComplete { get; private set; }
        //public PersonEffectsHandler PersonEffectsHandler => _personEffectsHandler;
        public bool IsDoubleEffect => _personEffectsHandler.DoubleEffectHandler.IsActive;
        public bool TryUseScarecrowEffect => _personEffectsHandler.ScarecrowEffectHandler.TryUse();
        public bool IsWiseEffectActive => _personEffectsHandler.WiseMonkEffectHandler.IsActive;

        public IEnumerable<int> FreeNumbers => _numbersStateWatcher.FreeNumbers;
        public IEnumerable<int> CheckedNumbers => _numbersStateWatcher.CheckedNumbers;
        public IEnumerable<int> LastSelectedNumbers => _lastSelectedNumbersWatcher.LastSelectedNumbers;

        protected CancellationToken Token => _turnToken.Token;

        private bool? IsPlayersAction => this is IPlayerObject ? true : this is IEnemyAIObject ? false : null;

        public void StartStep()
        {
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
            if (cards is null)
            {
                return;
            }

            if (cards.Count > _discover.MaxSeats)
            {
                throw new Exception("Пытаемся закинуть в discover больше карт чем можем");
                //return;
            }

            DiscoverActivateData discoverActivateData = new DiscoverActivateData(cards, activateMessage, discoverResult);

            _discover.Activate(discoverActivateData);
        }

        public void LookCards(LookCardMenuActivateData activateData, Action callback = null)
        {
            _lookCardMenu.Activate(activateData);

            WaitingToInvoke(_lookCardMenu, callback).Forget();
        }

        public void AttackActivate(int countNumbers = 1, Action callback = null, RestrictionType? restrictionType = null)
        {
            ActivateSelectMenu(_attackMenu, countNumbers, callback, restrictionType);
        }

        public void ChoiceActivate(int countNumbers, Action callback = null, RestrictionType? restrictionType = null)
        {
            ActivateSelectMenu(_choiceMenu, countNumbers, callback, restrictionType);
        }

        public void ChoiceImitationActivate(int countNumbers, Action callback = null, RestrictionType? restrictionType = null)
        {
            ActivateSelectMenu(_choiceMenuImitation, countNumbers, callback, restrictionType);
        }

        //public void Capitulate()
        //{
        //    _loseActions.Activate();
        //}

        public bool IsSuccessChoiceTowerNumber(int number)
        {
            return _cardNumberKeeper.Card.IsSuccessChoice(number);
        }

        //private IEnumerator WaitUntilCapitulate()
        //{
        //    yield return new WaitForSeconds(5f);

        //    Bus.Fire(new PersonWinSignal(this));
        //}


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
            return _drawCardRoot.DrawCards(countCards, token, callback);
        }

        int IDrawCardManager.DrawCard(Card card, CancellationToken token, Action callback, int indexAdd)
        {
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
            _personEffectsHandler.JusticeBullEffectHandler.Activate();
        }

        public void ActivateSkipTurns(Card card)
        {
            _personEffectsHandler.SkipTurnEffectHandler.Activate(card);
        }

        public bool TryActivateGnomeEffect(out int countTurns)
        {
            return _personEffectsHandler.GnomeEffectCounter.TryActivate(out countTurns);
        }

        public int BrothersCounter => _personEffectsHandler.BrothersEffectHandler.ExtraCount;

        public void UpgradeBrothers(int increaseValue)
        {
            _personEffectsHandler.BrothersEffectHandler.Upgrade(increaseValue);
        }

        public void ActivateDoubleEffect(Card card)
        {
            _personEffectsHandler.DoubleEffectHandler.Activate(card);
        }

        public void AddCurse(Card card)
        {
            _personEffectsHandler.CurseEffectHandler.Activate(card);
        }

        public void AddCurse(int countTurns)
        {
            _personEffectsHandler.CurseEffectHandler.Activate(countTurns);
        }

        public void ActivateSlimeEffect(Card card)
        {
            _personEffectsHandler.SlimeEffectHandler.Activate(card);
        }

        //public abstract void ActivateSharpSnakeEffect(Action callback);

        public void ActivateFireDraw(Card card)
        {
            _personEffectsHandler.FireEffectHandler.Activate(card);
        }

        public void ActivateFatesInevitability(Card card, int countTurns)
        {
            _personEffectsHandler.FatesInevitabilityHandler.Activate(card, countTurns);
        }

        public void ActivateScarecrowEffect(int countTurns, Card card)
        {
            _personEffectsHandler.ScarecrowEffectHandler.Activate(countTurns, card);
        }

        public void ActivateWiseMonkEffect(Card card)
        {
            _personEffectsHandler.WiseMonkEffectHandler.Activate(card);
        }

        public void ActivateFalsePrinceEffect(CallbackHandler callbackHandler)
        {
            _personEffectsHandler.FalsePrinceEffectHandler.Activate(callbackHandler);
        }

        public void ActivateFallenGuardianEffect()
        {
            _personEffectsHandler.FallenGuardianEffectHandler.Activate();
        }

        //public void DeactivateSlimeEffect()
        //{

        //}
    }
}