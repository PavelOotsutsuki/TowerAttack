using Tools;
using UnityEngine;
using Tools;

namespace Cards.Sounds
{
    public interface ICardSoundConfig : IData
    {
        public AudioClip[] Sounds { get; }
    }
}