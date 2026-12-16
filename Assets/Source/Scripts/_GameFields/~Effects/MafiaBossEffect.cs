using Cards;
using GameFields.Persons;
using System.Collections.Generic;
using GameFields.Persons.Discovers;
using GameFields.CardTransits;
using Cysharp.Threading.Tasks;
using Tools.Utils;

namespace GameFields.Effects
{
    public class MafiaBossEffect : Effect
    {
        private const int CountViewCards = 2;
        private readonly string _activateDiscoverMessage = "Выберете, какую карту заберете";

        private Person _activePerson; // readonly
        private IPersonObject _deactivePerson; // readonly

        private CardTransitManager _transitManager; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public MafiaBossEffect(IPersonObject deactivePerson, CardLocationViewRoot viewRoot,
            CardTransitManager transitManager, ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _deactivePerson = deactivePerson;
            _transitManager = transitManager;
            _viewRoot = viewRoot;
            _typesRoot = typesRoot;

            Play();
        }

        protected override string GetName() => nameof(MafiaBossEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _deactivePerson = null;
            _transitManager = null;
            _viewRoot = null;
            _typesRoot = null;

            base.OnDispose();
        }

        protected override async UniTask OnPlaying()
        {
            HandTypes deactivePersonHandTypes = _typesRoot.GetPersonTypes(_deactivePerson).Hand;
            ViewType handView = deactivePersonHandTypes.ViewType;

            PersonTypes activePersonTypes = _typesRoot.GetPersonTypes(_activePerson);

            if (_viewRoot.TryView(out IReadOnlyList<Card> cardsHand, CountViewCards, handView) == false)
            {
                return;
            }

            TransitFromType handFrom = deactivePersonHandTypes.FromType;
            TransitToType handTo = activePersonTypes.Hand.ToType;

            if (cardsHand.Count == 1)
            {
                bool isTransit = false;
                _transitManager.TransitCard(cardsHand[0], handFrom, handTo, callback: () => isTransit = true);

                await UniTask.WaitUntil(() => isTransit, cancellationToken: Token);
                return;
            }

            DiscoverResult discoverResult = new DiscoverResult();
            _activePerson.DiscoverCards(cardsHand, _activateDiscoverMessage, discoverResult);

            await UniTask.WaitUntil(() => discoverResult.Result != null, cancellationToken: Token);

            Card cardToTake = null;
            Card cardToFire = null;

            for (int i = 0; i < cardsHand.Count; i++)
            {
                if (ReferenceEquals(cardsHand[i], discoverResult.Result))
                {
                    cardToTake = cardsHand[i];
                }
                else
                {
                    cardToFire = cardsHand[i];
                    cardToFire.SetVisibleForPlayerExtra();
                }
            }

            _transitManager.TransitCard(cardToTake, handFrom, handTo);

            TransitFromType fireHandFrom = handFrom;
            TransitToType firePoolTo = activePersonTypes.FirePool;
            //int index = _viewRoot.IndexOf(handView, cardToFire);
            bool isFireComplete = false;

            //_transitManager.TransitCard(cardToFire, fireHandFrom, firePoolTo, () => isFireComplete = true, index);
            _transitManager.TransitCard(cardToFire, fireHandFrom, firePoolTo, () => isFireComplete = true);

            await UniTask.WaitUntil(() => isFireComplete, cancellationToken: Token);

            Utils.WaitUntilDispose(discoverResult, discoverResult, Token).Forget();
        }

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Босса Мафии окончен");
        //}
    }
}