using UnityEngine;

namespace Cards.Sounds
{
    public class CardSoundConfigDB : ICardSoundConfig
    {
        private readonly AudioClip[] _sounds;
        public CardSoundConfigDB(AudioClip[] sounds)
        {
            _sounds = sounds;
        }
        public AudioClip[] Sounds => _sounds;
    }
}