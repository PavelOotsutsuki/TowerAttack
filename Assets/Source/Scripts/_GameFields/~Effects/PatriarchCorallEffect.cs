using Cards;
using GameFields.Persons;
using System.Collections.Generic;
using GameFields.Persons.Discovers;
using GameFields.Persons.DrawCards;
using GameFields.CardTransits;
using Cysharp.Threading.Tasks;
using Tools.Utils;

namespace GameFields.Effects
{
    public class PatriarchCorallEffect : Effect
    {
        private readonly int _countDrawCards = 3;
        private readonly string _activateDiscoverMessage = "Выберете, какую карту отдадите противнику";

        private Person _activePerson; // readonly
        private IPersonObject _deactivePerson; // readonly

        private CardTransitManager _transitManager; // readonly
        private IDrawCardManager _drawCardManager; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public PatriarchCorallEffect(IPersonObject deactivePerson, CardTransitManager transitManager,
            ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _deactivePerson = deactivePerson;
            _transitManager = transitManager;
            _typesRoot = typesRoot;

            _drawCardManager = data.ActivePerson;

            Play();
        }

        protected override string GetName() => nameof(PatriarchCorallEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _deactivePerson = null;
            _transitManager = null;
            _drawCardManager = null;
            _typesRoot = null;

            base.OnDispose();
        }

        protected override async UniTask OnPlaying()
        {
            List<Card> cards = _drawCardManager?.DrawCards(_countDrawCards, Token);

            if (cards is null)
            {
                return;
            }

            if (cards.Count <= 0)
            {
                return;
            }

            DiscoverResult discoverResult = new DiscoverResult();
            _activePerson.DiscoverCards(cards, _activateDiscoverMessage, discoverResult);

            await UniTask.WaitUntil(() => discoverResult.Result != null, cancellationToken: Token);

            TransitFromType handFrom = _typesRoot.GetPersonTypes(_activePerson).Hand.FromType;
            TransitToType handTo = _typesRoot.GetPersonTypes(_deactivePerson).Hand.ToType;

            _transitManager.TransitCard((Card)discoverResult.Result, handFrom, handTo);

            Utils.WaitUntilDispose(discoverResult, discoverResult, Token).Forget();
        }

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("End patriarch corall effect");
        //}
    }
}