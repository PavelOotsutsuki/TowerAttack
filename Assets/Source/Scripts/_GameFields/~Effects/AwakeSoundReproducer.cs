using System;
using System.Linq;
using Cards.Sounds;
using GameFields.CardTransits;
using UnityEngine;
using Tools;

namespace GameFields.Effects
{
    public class AwakeSoundReproducer : IDisposable
    {
        private CardSoundRoot _cardSoundRoot; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private IPersonsState _personsState; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly
        private bool _isDisposed = false;
        public AwakeSoundReproducer(CardSoundRoot cardSoundRoot, CardLocationViewRoot viewRoot, ViewTransitTypesRoot typesRoot,
            IPersonsState personsState)
        {
            _cardSoundRoot = cardSoundRoot;
            _viewRoot = viewRoot;
            _personsState = personsState;
            _typesRoot = typesRoot;
        }
        public void Dispose()
        {
            if (_isDisposed)
            {
                Debug.LogError($"Лишний Dispose() {GetType().Name}-а");
                return;
            }

            _isDisposed = true;
            Debug.Log($"Dispose: {GetType().Name}()");

            _cardSoundRoot = null;
            _viewRoot = null;
            _personsState = null;
            _typesRoot = null;
        }
        ~AwakeSoundReproducer()
        {
            Debug.Log($"Destructor: {GetType().Name}()");
        }

        public void Play(CardSoundLogic cardSoundLogic)
        {            
            if (_isDisposed)
                throw new Exception($"Объект {GetType().Name} is Disposed!");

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