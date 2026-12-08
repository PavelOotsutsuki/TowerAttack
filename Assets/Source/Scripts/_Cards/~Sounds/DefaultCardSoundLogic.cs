using UnityEngine;

namespace Cards.Sounds
{
    public class DefaultCardSoundLogic : CardSoundLogic, IAwakeSoundKeeper
    {
        public AudioClip AwakeSound { get { CheckThis(); return AudioClips[0]; } }
    }
}