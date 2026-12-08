using Cards.Sounds;
using Tools;

namespace Cards.Effects
{
    internal class CardEffectManager : TowerAttackDisposableClass
    {
        private IEffectFactory _effectFactory; // readonly
        private ICardEffectConfig _cardEffectConfig; // readonly
        private CardSoundLogic _cardSoundLogic; // readonly

        public CardEffectManager(ICardEffectConfig cardEffectConfig, IEffectFactory effectFactory, CardSoundLogic cardSoundLogic)
        {
            _cardEffectConfig = cardEffectConfig;
            _effectFactory = effectFactory;
            _cardSoundLogic = cardSoundLogic;
        }

        protected override void OnDispose()
        {
            _effectFactory = null;
            _cardEffectConfig = null;
            _cardSoundLogic = null;

            base.OnDispose();
        }

        public void Play(Card card)
        {
            CheckThis();

            CardEffectConfigPair effectConfigPair = new CardEffectConfigPair(card, _cardEffectConfig, _cardSoundLogic);
            _effectFactory.Create(effectConfigPair);
        }
    }
}