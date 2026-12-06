using Cards.Effects;
using UnityEngine;
using Tools;

namespace Cards
{
    public interface ICardCreator
    {
        public Card CreateCard(EffectType cardName, Transform parent);
    }
}