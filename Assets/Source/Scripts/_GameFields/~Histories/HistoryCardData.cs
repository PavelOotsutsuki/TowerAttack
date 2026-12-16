using Cards;
using Cards.Views;
using Tools;

namespace GameFields.Histories
{
    public class HistoryCardData : TowerAttackDisposableClass// : IData // Убрал тк слишком жестко для IData
    {
        private readonly bool _canView;
        private CardViewData _cardViewData; // readonly

        public HistoryCardData(Card card)
        {
            _canView = card.IsVisibleByPlayer;
            //_canView = true; // УБРАТЬ!
            _cardViewData = _canView ? card.ViewData : null;
        }

        protected override void OnDispose()
        {
            _cardViewData = null;

            base.OnDispose();
        }

        public bool EqualsCardViewData(HistoryCardData historyCardData)
        {
            if (_cardViewData == null)
                return false;

            if (historyCardData == null)
                return false;

            return _cardViewData == historyCardData._cardViewData;
        }

        public bool CanView { get { CheckThis(); return _canView; } }
        public string Name { get { CheckThis(); return _cardViewData is null ? "?" : _cardViewData.Name; } }
        public string Number { get { CheckThis(); return _cardViewData is null ? "?" : _cardViewData.Number.ToString(); } }
        public CardViewData CardViewData { get { CheckThis(); return _cardViewData; } }
        //public string NumberForDB => _cardViewData.Number.ToString(); // УБРАТЬ!!!
    }
}