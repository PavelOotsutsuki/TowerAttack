using Cards.Effects;

namespace Cards.Animations
{
    internal class CardSpriteModeManager
    {
        private bool _isCursed;

        public CardSpriteModeManager(EffectType effectType)
        {
            _isCursed = false;

            SetCurseByEffect(effectType); 
        }

        public bool IsCursed => _isCursed;

        public void SetCurseMode()
        {
            _isCursed = true;
        }

        private void SetCurseByEffect(EffectType effectType)
        {
            if (effectType == EffectType.CursedMark)
            {
                _isCursed = true;
            }
        }
    }
}