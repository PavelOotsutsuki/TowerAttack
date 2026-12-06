using System;
using Cards.AiLogics;
using Cards.Effects;
using UnityEngine;
using Tools;

namespace GameFields.Persons
{
    public class PersonEffectKeeper : IReadOnlyPersonEffectKeeper, IDisposable
    {
        // private IReadOnlyPersonEffect _lastPersonEffect;
        private ICardEffectConfig _cardEffectConfig;
        private CardDataForAiLogic _cardDataForAiLogic;

        public PersonEffectKeeper()
        {
            _cardEffectConfig = null;
            _cardDataForAiLogic = new CardDataForAiLogic();
        }

        // public IReadOnlyPersonEffect PersonEffect => _cardEffectConfig;
        public ICardEffectConfig LastEffect => _cardEffectConfig == null ? ScriptableObject.CreateInstance<CardEffectConfig>() : _cardEffectConfig;
        public CardDataForAiLogic CardDataForAiLogic => _cardDataForAiLogic;

        public void Dispose()
        {
            _cardEffectConfig = null;
            // _cardDataForAiLogic = null;
        }

        public void SetLastPersonEffect(PersonEffect personEffect)
        {
            _cardEffectConfig = personEffect.CardEffectConfig;
            _cardDataForAiLogic = personEffect.CardDataForAiLogic;
        }
        // public void SetLastPersonEffect(CardEffectConfig cardEffectConfig)
        // {
        //     _cardEffectConfig = cardEffectConfig;
        // }
    }
}