using Cards;
using GameFields.CardTransits;
using Tools;

namespace GameFields.Persons.Fires
{
    public class ExtraFireSeatActionRoot : TowerAttackDisposableClass
    {
        private PyromancersManuscriptFireAction _pyromancersManuscriptFireAction; // readonly

        public ExtraFireSeatActionRoot(PyromancersManuscriptFireAction pyromancersManuscriptFireAction)
        {
            _pyromancersManuscriptFireAction = pyromancersManuscriptFireAction;
        }

        protected override void OnDispose()
        {
            _pyromancersManuscriptFireAction.Dispose();

            _pyromancersManuscriptFireAction = null;

            base.OnDispose();
        }

        public void Play(Card card, ICardSeatable cardSeatable, int index, CallbackHandler callbackHandler)
        {
            CheckThis();

            if (card.IsPyromancersManuscript)
            {
                _pyromancersManuscriptFireAction.Play(card, cardSeatable, index, callbackHandler);
                return;
            }

            callbackHandler.Complete();
        }
    }
}