using System.Linq;
using UnityEngine;
using Tools;

namespace Cards.Sounds
{
    public abstract class CardSoundLogic : TowerAttackMonoBehaviour
    {
        protected AudioClip[] AudioClips;

        public void Init(AudioClip[] audioClips)
        {
            AudioClips = audioClips;
        }
    }
}