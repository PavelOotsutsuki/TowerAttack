using Tools;
using UnityEngine;

namespace Cards.Sounds
{
    public class CardSoundRoot : TowerAttackDisposableClass, IVolume
    {
        private IVolume _soundConfig; // readonly
        private readonly float _maxVolume = 1f;

        public CardSoundRoot(IVolume soundConfig)
        {
            _soundConfig = soundConfig;
        }

        protected override void OnDispose()
        {
            _soundConfig = null;

            base.OnDispose();
        }

        public float Percent { get { CheckThis(); return _soundConfig.Percent; } }

        private float Volume { get { CheckThis(); return _maxVolume * _soundConfig.Percent; } }

        public void Play(AudioClip clip)
        {
            CheckThis();

            AudioSource.PlayClipAtPoint(clip, Vector3.zero, Volume);
        }

        public void SetVolumePercent(float percent)
        {
            CheckThis();

            _soundConfig.SetVolumePercent(percent);
        }
    }
}