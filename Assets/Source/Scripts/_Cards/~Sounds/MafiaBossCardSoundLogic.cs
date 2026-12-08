using UnityEngine;

namespace Cards.Sounds
{
    public class MafiaBossCardSoundLogic : CardSoundLogic
    {
        public AudioClip DefaultAwakeSound { get { CheckThis(); return AudioClips[0]; } }
        public AudioClip OneCardAwakeSound { get { CheckThis(); return AudioClips[1]; } }
        public AudioClip ZeroCardAwakeSound { get { CheckThis(); return AudioClips[2]; } }
    }
}