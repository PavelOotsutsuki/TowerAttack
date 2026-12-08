using Cards;
using System.Collections.Generic;
using GameFields.Persons;
using GameFields.CardTransits;
using Cysharp.Threading.Tasks;

namespace GameFields.Effects
{
    public class TimeMistressEffect : Effect
    {
        private Person _activePerson; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private CardTransitManager _transitManager; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public TimeMistressEffect(CardLocationViewRoot viewRoot, CardTransitManager transitManager,
             ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;

            _viewRoot = viewRoot;
            _transitManager = transitManager;
            _typesRoot = typesRoot;

            Play();
        }

        protected override string GetName() => nameof(TimeMistressEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _viewRoot = null;
            _transitManager = null;
            _typesRoot = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Повелительницы времени закончен");
        //}

        protected override async UniTask OnPlaying()
        {
            TransitToType handTo = _typesRoot.GetPersonTypes(_activePerson).Hand.ToType;
            DiscardPileTypes discardPileTypes = _typesRoot.DiscardPile;

            ViewType discardPileView = discardPileTypes.ViewType;
            TransitFromType discardPileFrom = discardPileTypes.FromType;

            if (_viewRoot.TryView(out IReadOnlyList<Card> cards, 1, discardPileView))
            {
                Card card = cards[0];

                bool isTransit = false;

                _transitManager.TransitCard(card, discardPileFrom, handTo, () => isTransit = true);
                await UniTask.WaitUntil(() => isTransit, cancellationToken: Token);
            }
        }
    }
}