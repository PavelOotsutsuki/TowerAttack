using Cards;
using Cards.DependencyInterlayers;
using GameFields.Persons.SelectMenues.Attacks;
using GameFields.Persons.SelectMenues;
using Tools;
using Tools.CommonAnimations;
using UnityEngine;
using Tools;
using Zenject;
using GameFields.Histories;
using Cysharp.Threading.Tasks;
using System.Threading;
using Servers;

namespace GameFields.Persons.Towers
{
    public abstract class CardAttackZone : TowerAttackMonoBehaviour, IAttackable, IPersonObject, IAttackCardKeeper, ICompletable
    {
        [SerializeField] private CardAttackZoneData _data;

        [Inject] private FightProcessDBManager _fightProcessDBManager;

        //private InvertCardAnimation _invertCardAnimation;
        private ShakeAnimation _shakeAnimation;

        private ISelectMenuActivator _attackMenu;
        private IReadOnlyRectTransformable _tower;
        private HistoryRoot _historyRoot;

        //private DiscardPile _discardPile;
        protected SignalBus Bus;
        //protected ICompletable AttackHandler;

        private Card _currentCard;

        private bool _isComplete;

        public bool IsComplete => _isComplete;

        //[Inject]
        //public void Construct(DiscardPile discardPile, SignalBus bus)
        //{
        //    _discardPile = discardPile;
        //    Bus = bus;

        //    _isComplete = false;
        //}

        public Card SeizeAttackingCard
        {
            get
            {
                Card currentCard = _currentCard;

                _currentCard = null;
                return currentCard;
            }
        }

        private bool? IsPlayersAction => this is IPlayerObject ? true : this is IEnemyAIObject ? false : null;

        public void Init(ISelectMenuActivator attackMenu, IReadOnlyRectTransformable tower, SignalBus bus,
            HistoryRoot historyRoot)//, ICompletable attackHandler)
        {
            _attackMenu = attackMenu;
            _tower = tower;
            _historyRoot = historyRoot;
            Bus = bus;
            //AttackHandler = attackHandler;

            //_invertCardAnimation = new InvertCardAnimation(_data.InvertCardAnimationData);
            _shakeAnimation = new ShakeAnimation(_data.ShakeAnimationConfig);
        }

        public void Attack(Card card)
        {
            _isComplete = false;
            _currentCard = card;

            AttackProcessingActivate();

            ActivatingAttack(card, card.CardToken).Forget();
        }

        protected abstract void AttackProcessingActivate();
        protected abstract string GetName();

        private async UniTask ActivatingAttack(Card card, CancellationToken token)
        {
            //_currentCard = card;

            ReadOnlyRectTransform towerTransform = _tower.RORTransform;

            AttackAnimation attackAnimation = new AttackAnimation(card.CardMovement, card.RORTransform,
                towerTransform.GetLocalPosition(), towerTransform.GetRect(), _data.AttackAnimationData);

            attackAnimation.Play(token);

            await UniTask.WaitUntil(() => attackAnimation.IsComplete, cancellationToken: token);

            _shakeAnimation.Play(token);

            SelectMenuActivateData attackMenuActivateData = new SelectMenuActivateData(_data.NeedSelectForAttack);
            //AttackMenuActivateData attackMenuActivateData = new AttackMenuActivateData(49);

            _attackMenu.Activate(attackMenuActivateData);

            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, card.LogID, "ATTACKING TOWER", GetName());
            HistoryCardData historyCardData = new HistoryCardData(card);
            HistoryData historyData = new HistoryData(this, "Атака: ", historyCardData);
            _historyRoot.AddMsg(historyData);

            await UniTask.WaitUntil(() => _attackMenu.IsComplete, cancellationToken: token);

            _isComplete = true;
        }

        //void ISelectResultHandler.SetResult(SetSelectResultData data)
        //{
        //    switch (data.ResultType)
        //    {
        //        case ResultType.Success:
        //            StartCoroutine(SuccessAttackProcessing());
        //            break;
        //        case ResultType.Falled:
        //            StartCoroutine(FalledAttackProcessing());
        //            break;
        //        default:
        //            throw new System.Exception("Неизвестный ResultType");
        //    }
        //}

        //private IEnumerator FalledAttackProcessing()
        //{
        //    if (_currentCard is not null)
        //    {
        //        _invertCardAnimation.Play(_currentCard);

        //        yield return new WaitUntil(() => _invertCardAnimation.IsComplete);

        //        _discardPile.SeatCard(_currentCard);

        //        _currentCard = null;
        //    }

        //    _isComplete = true;
        //}

        //private IEnumerator SuccessAttackProcessing()
        //{
        //    if (_currentCard is not null)
        //    {
        //        _invertCardAnimation.Play(_currentCard);

        //        yield return new WaitUntil(() => _invertCardAnimation.IsComplete);

        //        _discardPile.SeatCard(_currentCard);

        //        _currentCard = null;
        //    }

        //    _tower.Boom();

        //    yield return new WaitForSeconds(_data.DelayBeforeStartingEndFightActions);

        //    Bus.Fire(new PersonWinSignal(this));
        //}
    }
}