using UnityEngine;
using Tools;

namespace Cards.Sounds
{
    public abstract class CardSoundLogic : TowerAttackMonoBehaviour
    {
        protected AudioClip[] AudioClips;

        public void Init(AudioClip[] audioClips)
        {
            StartInit();

            AudioClips = audioClips;
        }

        protected override void OnBeforeDestroy()
        {
            AudioClips = null;

            base.OnBeforeDestroy();
        }
    }
}