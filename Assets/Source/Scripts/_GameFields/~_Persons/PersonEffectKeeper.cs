using Cards.AiLogics;
using Cards.Effects;
using UnityEngine;
using Tools;

namespace GameFields.Persons
{
    public class PersonEffectKeeper : TowerAttackDisposableClass, IReadOnlyPersonEffectKeeper
    {
        // private IReadOnlyPersonEffect _lastPersonEffect;
        private ICardEffectConfig _cardEffectConfig;
        private CardDataForAiLogic _cardDataForAiLogic;

        public PersonEffectKeeper()
        {
            _cardEffectConfig = null;
            _cardDataForAiLogic = new CardDataForAiLogic();
        }

        protected override void OnDispose()
        {
            _cardEffectConfig = null;

            base.OnDispose();
        }

        // public IReadOnlyPersonEffect PersonEffect => _cardEffectConfig;
        public ICardEffectConfig LastEffect { get { CheckThis(); return _cardEffectConfig == null ? ScriptableObject.CreateInstance<CardEffectConfig>() : _cardEffectConfig; } }
        public CardDataForAiLogic CardDataForAiLogic { get { CheckThis(); return _cardDataForAiLogic; } }

        public void SetLastPersonEffect(PersonEffect personEffect)
        {
            CheckThis();

            _cardEffectConfig = personEffect.CardEffectConfig;
            _cardDataForAiLogic = personEffect.CardDataForAiLogic;
        }
        // public void SetLastPersonEffect(CardEffectConfig cardEffectConfig)
        // {
        //     _cardEffectConfig = cardEffectConfig;
        // }
    }
}