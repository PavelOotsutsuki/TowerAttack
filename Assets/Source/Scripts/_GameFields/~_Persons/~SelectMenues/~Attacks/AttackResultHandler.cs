using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CommonAnimations;
using GameFields.DiscardPiles;
using Servers;
using Tools;

namespace GameFields.Persons.SelectMenues.Attacks
{
    public abstract class AttackResultHandler : TowerAttackDisposableClass, ISelectResultHandler, ICompletable, IPersonObject
    {
        private InvertCardAnimation _invertCardAnimation; // readonly
        private DiscardPile _discardPile; // readonly
        private LoseActions _loseActions; // readonly
        private IAttackCardKeeper _attackCardKeeper; // readonly
        private AttackResultHandlerData _data; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly

        private Card _currentCard;
        private bool _isComplete;
        private bool _isActive;

        public AttackResultHandler(DiscardPile discardPile, LoseActions loseActions, IAttackCardKeeper attackCardKeeper,
            AttackResultHandlerData data, FightProcessDBManager fightProcessDBManager)
        {
            _discardPile = discardPile;
            _loseActions = loseActions;
            _attackCardKeeper = attackCardKeeper;
            _data = data;
            _fightProcessDBManager = fightProcessDBManager;

            _isComplete = false;
            _isActive = false;

            _invertCardAnimation = new InvertCardAnimation(_data.InvertCardAnimationData);
        }

        protected override void OnDispose()
        {
            _invertCardAnimation.Dispose();

            _invertCardAnimation = null;
            _discardPile = null;
            _loseActions = null;
            _attackCardKeeper = null;
            _data = null;
            _fightProcessDBManager = null;
            _currentCard = null;

            base.OnDispose();
        }

        public bool IsComplete { get { CheckThis(); return _isComplete && _isActive; } }

        protected virtual bool? IsPlayersAction => null;

        public void SetResult(SetSelectResultData data)
        {
            CheckThis();

            _isComplete = false;
            _isActive = true;

            SettingResult(data).Forget();
        }

        protected virtual UniTask OnSettingResult(SetSelectResultData data)
        {
            _currentCard = _attackCardKeeper.SeizeAttackingCard;
            return UniTask.CompletedTask;
        }

        protected abstract string GetName();

        private async UniTask SettingResult(SetSelectResultData data)
        {
            await OnSettingResult(data);
            //Debug.Log($"AttackResultHandler {data.ResultType}");
            switch (data.ResultType)
            {
                case ResultType.Success:
                    await SuccessAttackProcessing(data);
                    break;
                case ResultType.Falled:
                    await FalledAttackProcessing(data);
                    break;
                default:
                    throw new System.Exception("Неизвестный ResultType");
            }

            await UniTask.Delay(1000, cancellationToken: data.Token);
            _isActive = false;
        }

        private async UniTask FalledAttackProcessing(CancellationTokenData data)
        {
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, null, "FALLED", GetName());

            if (_currentCard is not null)
            {
                _invertCardAnimation.Play(_currentCard, data.Token);

                await UniTask.WaitUntil(() => _invertCardAnimation.IsComplete, cancellationToken: data.Token);

                _discardPile.SeatCard(_currentCard);
            }

            _isComplete = true;
        }

        private async UniTask SuccessAttackProcessing(CancellationTokenData data)
        {
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, null, "SUCCESS", GetName());

            if (_currentCard is not null)
            {
                _invertCardAnimation.Play(_currentCard, data.Token);

                await UniTask.WaitUntil(() => _invertCardAnimation.IsComplete, cancellationToken: data.Token);

                _discardPile.SeatCard(_currentCard);
            }

            _loseActions.Activate(data);

            // не было, и не надо. Кнопка при победе переворачивтаься не должна
            //_isComplete = true;
        }
    }
}