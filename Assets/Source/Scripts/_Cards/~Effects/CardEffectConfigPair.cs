using Cards.Sounds;

namespace Cards.Effects
{
    public class CardEffectConfigPair
    {
        private readonly Card _card;
        private readonly ICardEffectConfig _cardEffectConfig;
        private readonly CardSoundLogic _cardSoundLogic;

        // private DateTime _dteCreate;
        // private string _cardNumber;

        public CardEffectConfigPair(Card card, ICardEffectConfig cardEffectConfig, CardSoundLogic cardSoundLogic)
        {
            _card = card;
            _cardEffectConfig = cardEffectConfig;
            _cardSoundLogic = cardSoundLogic;

            // _dteCreate = DateTime.Now;
            // _cardNumber = _card.EffectType.ToString();
        }

        // ~CardEffectConfigPair()
        // {
        //     Debug.Log($"Destructor: {GetType().Name}() _dteCreate: {_dteCreate}, _cardNumber: {_cardNumber}");
        // }
        
        public Card Card => _card;
        public ICardEffectConfig CardEffectConfig => _cardEffectConfig;
        public CardEffectData CardEffectData => new CardEffectData(_card, _cardEffectConfig.Duration, _cardSoundLogic);
    }
}