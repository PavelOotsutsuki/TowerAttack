using System.Collections.Generic;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Persons;
using GameFields.Persons.LookCardMenues;

namespace GameFields.Effects
{
    public class UndergrounderEffect : Effect
    {
        private const string MessageEnemy = "Соперник смотрит карты в конце колоды...";
        private const string MessagePlayer = "Карты в конце колоды, начиная с нижней";
        private const int CountLookCards = 3;

        private Person _activePerson; // readonly
        private CardLocationViewRoot _cardLocationViewRoot; // readonly

        public UndergrounderEffect(CardLocationViewRoot cardLocationViewRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _cardLocationViewRoot = cardLocationViewRoot;

            Play();
        }

        protected override string GetName() => nameof(UndergrounderEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _cardLocationViewRoot = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Подпольщика закончен");
        //}

        protected override async UniTask OnPlaying()
        {
            if (_cardLocationViewRoot.TryViewDeckLastCards(out IReadOnlyList<Card> cards, CountLookCards) == false)
            {
                return;
            }

            string personMessage = _activePerson is Player ? MessagePlayer : MessageEnemy;

            bool isEffectComplete = false;
            LookCardMenuActivateData lookCardMenuActivateData = new LookCardMenuActivateData(cards, personMessage);
            _activePerson.LookCards(lookCardMenuActivateData, () => isEffectComplete = true);

            await UniTask.WaitUntil(() => isEffectComplete, cancellationToken: Token);
        }
    }
}