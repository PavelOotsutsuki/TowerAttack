using Cards;
using System.Collections.Generic;
using GameFields.Persons;
using GameFields.CardTransits;
using Cysharp.Threading.Tasks;

namespace GameFields.Effects
{
    public class RightEyedSisterEffect : Effect
    {
        private const int CountCardsFromDeck = 1;

        private Person _activePerson; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private CardTransitManager _transitManager; // readonly

        public RightEyedSisterEffect(CardLocationViewRoot viewRoot, CardTransitManager transitManager,
            EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;

            _viewRoot = viewRoot;
            _transitManager = transitManager;

            Play();
        }

        protected override string GetName() => nameof(RightEyedSisterEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _viewRoot = null;
            _transitManager = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Правоглазой сестры закончен");
        //}

        protected override UniTask OnPlaying()
        {
            ViewType viewType = ViewType.Deck;

            if (_viewRoot.TryView(out IReadOnlyList<Card> cards, CountCardsFromDeck, viewType))
            {
                Card cardFromDeck = cards[0];

                _transitManager.TryExchangeTower(cardFromDeck, _activePerson, TowerTransitType.Deck);
            }

            return UniTask.CompletedTask;
        }
    }
}