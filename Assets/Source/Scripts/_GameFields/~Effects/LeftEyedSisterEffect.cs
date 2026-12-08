using Cards;
using System.Collections.Generic;
using GameFields.Persons;
using GameFields.Persons.Discovers;
using GameFields.CardTransits;
using Cysharp.Threading.Tasks;

namespace GameFields.Effects
{
    public class LeftEyedSisterEffect : Effect
    {
        private const int CountDiscoverFromHand = 3;

        private Person _activePerson; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private CardTransitManager _transitManager; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public LeftEyedSisterEffect(CardLocationViewRoot viewRoot, CardTransitManager transitManager,
            ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;

            _viewRoot = viewRoot;
            _transitManager = transitManager;
            _typesRoot = typesRoot;

            Play();
        }

        protected override string GetName() => nameof(LeftEyedSisterEffect);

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

        //    Debug.Log("Эффект Левоглазой сестры закончен");
        //}

        protected override async UniTask OnPlaying()
        {
            ViewType handView = _typesRoot.GetPersonTypes(_activePerson).Hand.ViewType;

            if (_viewRoot.TryView(out IReadOnlyList<Card> cards, CountDiscoverFromHand, handView))
            {
                using DiscoverResult discoverResult = new DiscoverResult();
                _activePerson.DiscoverCards(cards, "Выберите новую карту в замок", discoverResult);

                await UniTask.WaitUntil(() => discoverResult.IsComplete, cancellationToken: Token);

                _transitManager.TryExchangeTower((Card)discoverResult.Result, _activePerson, TowerTransitType.Hand);
            }
        }
    }
}