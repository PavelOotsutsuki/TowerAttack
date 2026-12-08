using Cards;
using GameFields.Persons;
using System.Collections.Generic;
using GameFields.InformationLabels;
using Tools.UI;
using Tools.Utils;
using System;
using GameFields.Persons.Discovers;
using GameFields.CardTransits;
using Cysharp.Threading.Tasks;

namespace GameFields.Effects
{
    public class MimeEffect : Effect
    {
        private const string TrueChoice = "ВЕРНО";
        private const string FalseChoice = "НЕВЕРНО";

        private readonly string _activateDeckDiscoverMessage = "Какая карта верхняя в колоде?";

        private Person _activePerson; // readonly
        private Person _deactivePerson; // readonly

        private CardLocationViewRoot _viewRoot; // readonly
        private InformationLabel _informationLabel; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        private Card _card; // readonly
        private EffectDuration _effectDuration; // readonly

        public MimeEffect(Person deactivePerson, CardLocationViewRoot viewRoot,
            InformationLabel informationLabel, ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _deactivePerson = deactivePerson;

            _viewRoot = viewRoot;
            _informationLabel = informationLabel;
            _typesRoot = typesRoot;

            _card = data.CardEffectData.Card;
            _effectDuration = data.EffectDuration;

            Play();
        }

        protected override string GetName() => nameof(MimeEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _deactivePerson = null;
            _viewRoot = null;
            _informationLabel = null;
            _typesRoot = null;
            _card = null;
            _effectDuration = null;

            base.OnDispose();
        }

        protected override async UniTask OnPlaying()
        {
            string activateMessage;
            LabelActivateData labelActivateData;
            InformationLabelActivateData informationLabelActivateData;

            ViewType handView = _typesRoot.GetPersonTypes(_deactivePerson).Hand.ViewType;

            Card handCard = null;

            if (_viewRoot.TryView(out IReadOnlyList<Card> cardHand, 1, handView))
            {
                handCard = cardHand[0];
            }

            Card deckTopCard = null;

            if (_viewRoot.TryViewDeckTopCards(out IReadOnlyList<Card> cardTopDeck, 1))
            {
                deckTopCard = cardTopDeck[0];
            }

            Card deckEndCard = null;

            if (_viewRoot.TryViewDeckLastCards(out IReadOnlyList<Card> cardEndDeck, 1))
            {
                deckEndCard = cardEndDeck[0];
            }

            if (deckEndCard == null || handCard == null || deckTopCard == deckEndCard)
            {
                if (deckEndCard == null && handCard == null)
                {
                    activateMessage = "И в колоде, и в руке противника пусто!";
                }
                else if (deckEndCard == null)
                {
                    activateMessage = "В колоде пусто!";
                }
                else if (deckTopCard == deckEndCard && handCard == null)
                {
                    activateMessage = "В колоде всего одна карта, а в руке карт нет вообще!";
                }
                else if (deckTopCard == deckEndCard)
                {
                    activateMessage = "В колоде всего одна карта!";
                }
                else if (handCard == null)
                {
                    activateMessage = "В руке противника пусто!";
                }
                else
                {
                    throw new Exception("Ошибка условия вывода сообщения для " + typeof(MimeEffect));
                }

                labelActivateData = new LabelActivateData(activateMessage);
                informationLabelActivateData = new InformationLabelActivateData(labelActivateData);
                _informationLabel.Activate(informationLabelActivateData);

                await UniTask.WaitUntil(() => _informationLabel.IsComplete, cancellationToken: Token);
                return;
            }

            using DiscoverResult discoverResult = new DiscoverResult();

            List<Card> discoverCards = new List<Card>()
            {
                handCard,
                deckTopCard,
                deckEndCard
            };

            discoverCards = Utils.Shuffle(discoverCards);

            _activePerson.DiscoverCards(discoverCards, _activateDeckDiscoverMessage, discoverResult);

            await UniTask.WaitUntil(() => discoverResult.IsComplete, cancellationToken: Token);

            if (ReferenceEquals(discoverResult.Result, deckTopCard))
            {
                _deactivePerson.ActivateSkipTurns(_card);
                _effectDuration.SetDuration(2);
                activateMessage = TrueChoice;
            }
            else
            {
                activateMessage = FalseChoice;
            }

            labelActivateData = new LabelActivateData(activateMessage);
            informationLabelActivateData = new InformationLabelActivateData(labelActivateData);

            await UniTask.WaitUntil(() => discoverResult.IsComplete, cancellationToken: Token);
            _informationLabel.Activate(informationLabelActivateData);

            await UniTask.WaitUntil(() => _informationLabel.IsComplete, cancellationToken: Token);
        }

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Мима окончен");
        //}
    }
}