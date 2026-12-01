using Cards.Effects;
using UnityEngine;

namespace Cards
{
    public interface ICardCreator
    {
        public Card CreateCard(EffectType cardName, Transform parent);
    }
}