using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using System.Collections.Generic;

namespace GameFields.Effects
{
    public class TimeChildEffect : Effect
    {
        private CardLocationViewRoot _viewRoot; // readonly
        private CardTransitManager _transitManager; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public TimeChildEffect(CardLocationViewRoot viewRoot, CardTransitManager transitManager,
            ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _viewRoot = viewRoot;
            _transitManager = transitManager;
            _typesRoot = typesRoot;

            Play();
        }

        protected override string GetName() => nameof(TimeChildEffect);

        protected override void OnDispose()
        {
            _viewRoot = null;
            _transitManager = null;
            _typesRoot = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Дитя времени закончен");
        //}

        protected override async UniTask OnPlaying()
        {
            FireRootTypes fireRootTypes = _typesRoot.FireRoot;
            ViewType fireRootView = fireRootTypes.ViewType;
            IEnumerable<Card> firedCards = _viewRoot.GetAllCards(fireRootView);
            List<Card> isSeats = new List<Card>();

            foreach (Card card in firedCards)
            {
                isSeats.Add(card);

                TransitFromType fireRootFrom = fireRootTypes.FromType;
                _transitManager.TransitCard(card, fireRootFrom, TransitToType.Deck, () => isSeats.Remove(card));

                await UniTask.WaitForSeconds(0.2f, cancellationToken: Token);
            }

            await UniTask.WaitUntil(() => isSeats.Count == 0, cancellationToken: Token);
        }
    }
}