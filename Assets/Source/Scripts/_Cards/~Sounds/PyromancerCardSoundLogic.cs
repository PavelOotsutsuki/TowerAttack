using UnityEngine;

namespace Cards.Sounds
{
    public class PyromancerCardSoundLogic : DefaultCardSoundLogic, IFireSoundKeeper
    {
        public AudioClip FireSound { get { CheckThis(); return AudioClips[1]; } }
    }
}