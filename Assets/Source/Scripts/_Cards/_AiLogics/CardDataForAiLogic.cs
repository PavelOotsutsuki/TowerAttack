using Cards.Effects;
using Cards.Views;
using Tools;

namespace Cards.AiLogics
{
    public struct CardDataForAiLogic : IData
    {
        // public CardCapability CardCapability { get; private set; }
        // public EffectType EffectType { get; private set; }
        // public bool IsCursed { get; private set; }

        private CardCapability _cardCapability;
        private EffectType _effectType;
        private bool _isCursed;

        public CardDataForAiLogic(CardCapability cardCapability, EffectType effectType, bool isCursed)
        {
            _cardCapability = cardCapability;
            _effectType = effectType;
            _isCursed = isCursed;
        }

        public CardCapability CardCapability => _cardCapability;
        public EffectType EffectType => _effectType;
        public bool IsCursed => _isCursed;
    }
}