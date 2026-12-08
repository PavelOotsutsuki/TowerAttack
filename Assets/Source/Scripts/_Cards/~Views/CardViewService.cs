using Cards.Views.BigCardViews;
using Tools;

namespace Cards.Views
{
    public class CardViewService : TowerAttackDisposableClass
    {
        private BigCardRoot _bigCardRoot; // readonly

        private IViewable _currentCard;
        private IViewable _currentCardFrame;

        public CardViewService(BigCardRoot bigCardRoot)
        {
            _bigCardRoot = bigCardRoot;
            _currentCard = null;
        }

        protected override void OnDispose()
        {
            _bigCardRoot = null;
            _currentCard = null;
            _currentCardFrame = null;

            base.OnDispose();
        }

        public bool IsView(IViewable viewable)
        {
            CheckThis();

            return _currentCard == viewable;
        }

        public void SetOverview(IViewable showableCard, BigCardRootActivateData bigCardRootActivateData, IViewable cardFrame)
        {
            CheckThis();

            ShowCurrentCard();

            _currentCard = showableCard;
            _currentCardFrame = cardFrame;

            _bigCardRoot.Activate(bigCardRootActivateData);
            _currentCard?.Hide();
            _currentCardFrame?.Hide();
        }

        public void SetDefaultView()
        {
            CheckThis();

            _bigCardRoot.Deactivate();

            ShowCurrentCard();
        }

        private void ShowCurrentCard()
        {
            _currentCard?.Show();
            _currentCardFrame?.Show();
        }
    }
}