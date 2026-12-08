using UnityEngine;

namespace Cards.Sounds
{
    public class GunnerCardSoundLogic : DefaultCardSoundLogic
    {
        public AudioClip ShotSound { get { CheckThis(); return AudioClips[1]; } }
    }
}