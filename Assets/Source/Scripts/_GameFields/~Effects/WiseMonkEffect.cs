using System.Collections.Generic;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Persons;
using GameFields.Persons.EffectHandlers;

namespace GameFields.Effects
{
    public class WiseMonkEffect : Effect
    {
        private CardLocationViewRoot _viewRoot; // readonly
        private DiscardManager _discardManager; // readonly
        private PersonEffectsHandlerRoot _effectsHandlerRoot; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly
        private Person _deactivePerson; // readonly
        private Card _card; // readonly

        public WiseMonkEffect(Person deactivePerson, CardLocationViewRoot viewRoot,
            DiscardManager discardManager, PersonEffectsHandlerRoot effectsHandlerRoot,
            ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _viewRoot = viewRoot;
            _discardManager = discardManager;
            _effectsHandlerRoot = effectsHandlerRoot;
            _typesRoot = typesRoot;
            _deactivePerson = deactivePerson;
            _card = data.CardEffectData.Card;

            Play();
        }

        protected override string GetName() => nameof(WiseMonkEffect);

        protected override void OnDispose()
        {
            _viewRoot = null;
            _discardManager = null;
            _effectsHandlerRoot = null;
            _typesRoot = null;
            _deactivePerson = null;
            _card = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Мудрого монаха закончен");
        //}

        protected override UniTask OnPlaying()
        {
            ViewType table = _typesRoot.GetPersonTypes(_deactivePerson).Table;

            IEnumerable<Card> enemyTableCards = _viewRoot.GetAllCards(table);

            IEnumerable<Card> tableCards = enemyTableCards;

            foreach (Card card in tableCards)
            {
                _discardManager.Discard(card);
                _effectsHandlerRoot.EndEffect(card);
            }

            _deactivePerson.ActivateWiseMonkEffect(_card);

            return UniTask.CompletedTask;
        }
    }
}