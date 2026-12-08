using System.Linq;
using Cards.Sounds;
using GameFields.CardTransits;
using UnityEngine;
using Tools;

namespace GameFields.Effects
{
    public class AwakeSoundReproducer : TowerAttackDisposableClass
    {
        private CardSoundRoot _cardSoundRoot; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private IPersonsState _personsState; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public AwakeSoundReproducer(CardSoundRoot cardSoundRoot, CardLocationViewRoot viewRoot, ViewTransitTypesRoot typesRoot,
            IPersonsState personsState)
        {
            _cardSoundRoot = cardSoundRoot;
            _viewRoot = viewRoot;
            _personsState = personsState;
            _typesRoot = typesRoot;
        }

        protected override void OnDispose()
        {
            _cardSoundRoot = null;
            _viewRoot = null;
            _personsState = null;
            _typesRoot = null;

            base.OnDispose();
        }

        public void Play(CardSoundLogic cardSoundLogic)
        {
            CheckThis();

            switch (cardSoundLogic)
            {
                case MafiaBossCardSoundLogic mafiaBossCardSoundLogic:
                    MafiaBossAwakeSoundPlay(mafiaBossCardSoundLogic);
                    break;
                case IAwakeSoundKeeper awakeSoundKeeper:
                    DefaultAwakeSoundPlay(awakeSoundKeeper);
                    break;
            }
        }

        private void DefaultAwakeSoundPlay(IAwakeSoundKeeper awakeSoundKeeper)
        {
            _cardSoundRoot.Play(awakeSoundKeeper.AwakeSound);
        }

        private void MafiaBossAwakeSoundPlay(MafiaBossCardSoundLogic mafiaBossCardSoundLogic)
        {
            //_personsState.Active is Player ? ViewType.HandAI : ViewType.HandPlayer;
            ViewType hand = _typesRoot.GetPersonTypes(_personsState.Deactive).Hand.ViewType;
            int countCardsInHand = _viewRoot.GetAllCards(hand).Count();

            AudioClip awakeClip;

            if (countCardsInHand == 0)
            {
                awakeClip = mafiaBossCardSoundLogic.ZeroCardAwakeSound;
            }
            else if (countCardsInHand == 1)
            {
                awakeClip = mafiaBossCardSoundLogic.OneCardAwakeSound;
            }
            else
            {
                awakeClip = mafiaBossCardSoundLogic.DefaultAwakeSound;
            }

            _cardSoundRoot.Play(awakeClip);
        }
    }
}