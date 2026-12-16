using Cards;
using Cards.DependencyInterlayers;
using GameFields.Persons.SelectMenues.Attacks;
using GameFields.Persons.SelectMenues;
using Tools;
using Tools.CommonAnimations;
using UnityEngine;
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

        private ShakeAnimation _shakeAnimation;

        private ISelectMenuActivator _attackMenu;
        private IReadOnlyRectTransformable _tower;
        private HistoryRoot _historyRoot;

        protected SignalBus Bus;

        private Card _currentCard;

        private bool _isComplete;

        public bool IsComplete { get { CheckThis(); return _isComplete; } }

        public Card SeizeAttackingCard
        {
            get
            {
                CheckThis();

                Card currentCard = _currentCard;

                _currentCard = null;
                return currentCard;
            }
        }

        private bool? IsPlayersAction => this is IPlayerObject ? true : this is IEnemyAIObject ? false : null;

        public void Init(ISelectMenuActivator attackMenu, IReadOnlyRectTransformable tower, SignalBus bus,
            HistoryRoot historyRoot)
        {
            StartInit();

            _attackMenu = attackMenu;
            _tower = tower;
            _historyRoot = historyRoot;
            Bus = bus;

            _shakeAnimation = new ShakeAnimation(_data.ShakeAnimationConfig);
        }

        protected override void OnBeforeDestroy()
        {
            _shakeAnimation.Dispose();

            _data = null;
            _fightProcessDBManager = null;
            _shakeAnimation = null;
            _attackMenu = null;
            _tower = null;
            _historyRoot = null;
            Bus = null;
            _currentCard = null;

            base.OnBeforeDestroy();
        }

        public void Attack(Card card)
        {
            CheckThis();

            _isComplete = false;
            _currentCard = card;

            AttackProcessingActivate();

            ActivatingAttack(card, card.CardToken).Forget();
        }

        protected abstract void AttackProcessingActivate();
        protected abstract string GetName();

        private async UniTask ActivatingAttack(Card card, CancellationToken token)
        {
            ReadOnlyRectTransform towerTransform = _tower.RORTransform;

            using AttackAnimation attackAnimation = new AttackAnimation(card.CardMovement, card.RORTransform,
                towerTransform.GetLocalPosition(), towerTransform.GetRect(), _data.AttackAnimationData);

            attackAnimation.Play(token);

            await UniTask.WaitUntil(() => attackAnimation.IsComplete, cancellationToken: token);

            _shakeAnimation.Play(token);

            SelectMenuActivateData attackMenuActivateData = new SelectMenuActivateData(_data.NeedSelectForAttack);

            _attackMenu.Activate(attackMenuActivateData);

            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, card.LogID, "ATTACKING TOWER", GetName());
            HistoryCardData historyCardData = new HistoryCardData(card);
            HistoryData historyData = new HistoryData(this, "Атака: ", historyCardData);
            _historyRoot.AddMsg(historyData);

            await UniTask.WaitUntil(() => _attackMenu.IsComplete, cancellationToken: token);

            _isComplete = true;
        }
    }
}