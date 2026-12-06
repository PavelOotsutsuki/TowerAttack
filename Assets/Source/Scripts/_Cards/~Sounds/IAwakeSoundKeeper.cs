using UnityEngine;
using Tools;

namespace Cards.Sounds
{
    public interface IAwakeSoundKeeper
    {
        public AudioClip AwakeSound { get; }
    }
}