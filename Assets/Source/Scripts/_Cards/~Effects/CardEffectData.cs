using Cards.Sounds;

namespace Cards.Effects
{
    public class CardEffectData
    {
        private readonly Card _card;
        private readonly int _duration;
        private readonly CardSoundLogic _cardSoundLogic;
        
        // private DateTime _dteCreate;
        // private string _cardNumber;
        public CardEffectData(Card card, int duration, CardSoundLogic cardSoundLogic)
        {
            _card = card;
            _duration = duration;
            _cardSoundLogic = cardSoundLogic;

            // _dteCreate = DateTime.Now;
            // _cardNumber = card.EffectType.ToString();
        }

        // ~CardEffectData()
        // {
        //     Debug.Log($"Destructor: {GetType().Name}() _dteCreate: {_dteCreate}, _cardNumber: {_cardNumber}");
        // }

        public Card Card => _card;
        public int Duration => _duration;
        public CardSoundLogic CardSoundLogic => _cardSoundLogic;
    }
}