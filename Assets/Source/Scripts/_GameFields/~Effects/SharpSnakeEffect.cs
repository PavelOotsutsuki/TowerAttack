using System.Collections.Generic;
using System.Linq;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Persons;
using GameFields.Persons.LookCardMenues;

namespace GameFields.Effects
{
    public class SharpSnakeEffect : Effect
    {
        private const string EnemyMessage = "Соперник смотрит ваши карты...";
        private const string PlayerMessage = "Карты противника";

        private Person _activePerson; // readonly
        private Person _deactivePerson; // readonly
        private CardLocationViewRoot _cardLocationViewRoot; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public SharpSnakeEffect(Person deactivePerson, CardLocationViewRoot cardLocationViewRoot,
            ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _deactivePerson = deactivePerson;

            _cardLocationViewRoot = cardLocationViewRoot;
            _typesRoot = typesRoot;

            Play();
        }

        protected override string GetName() => nameof(SharpSnakeEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _deactivePerson = null;
            _cardLocationViewRoot = null;
            _typesRoot = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Зоркой змеи закончен");
        //}

        protected override async UniTask OnPlaying()
        {
            //_deactivePerson.ActivateSharpSnakeEffect(CompleteEffect);
            ViewType handView = _typesRoot.GetPersonTypes(_deactivePerson).Hand.ViewType;

            IEnumerable<Card> cards = _cardLocationViewRoot.GetAllCards(handView);

            if (cards.Count() == 0)
                return;

            bool isEffectComplete = false;

            string personMessage = _activePerson is Player ? PlayerMessage : EnemyMessage;

            LookCardMenuActivateData lookCardMenuActivateData = new LookCardMenuActivateData(cards, PlayerMessage);
            _activePerson.LookCards(lookCardMenuActivateData, () => isEffectComplete = true);
            await UniTask.WaitUntil(() => isEffectComplete, cancellationToken: Token);
            //}
            //else
            //{
            //    LabelActivateData labelActivateData = new LabelActivateData(EnemyMessage);
            //    InformationLabelActivateData informationLabelActivateData = new InformationLabelActivateData(labelActivateData, 8f);

            //    _informationLabel.Activate(informationLabelActivateData);
            //    await UniTask.WaitUntil(() => _informationLabel.IsComplete, cancellationToken: Token);
            //}
        }
    }
}