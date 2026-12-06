using System.Collections.Generic;
using System.Linq;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Persons;
using Tools;
using UnityEngine;
using Tools;

namespace GameFields.Effects
{
    public class FallenGuardian_FalseChoiceEffect : Effect
    {
        private IPersonObject _activePerson; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private CardTransitManager _transitManager; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public FallenGuardian_FalseChoiceEffect(CardLocationViewRoot viewRoot,
            CardTransitManager transitManager, ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _viewRoot = viewRoot;
            _transitManager = transitManager;
            _typesRoot = typesRoot;

            Play();
        }

        protected override string GetName() => nameof(FallenGuardian_FalseChoiceEffect);
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Падшего Хранителя(2.0) закончен");
        //}

        public override void Dispose()
        {
            base.Dispose();

            _activePerson = null;
            _viewRoot = null;
            _transitManager = null;
            _typesRoot = null;
        }

        protected override async UniTask OnPlaying()
        {
            PersonTypes activePersonTypes = _typesRoot.GetPersonTypes(_activePerson);
            ViewType handView = activePersonTypes.Hand.ViewType;

            IEnumerable<Card> cardsInHand = _viewRoot.GetAllCards(handView);

            if (cardsInHand.Count() <= 0)
                return;

            TransitFromType handFrom = activePersonTypes.Hand.FromType;
            TransitToType firePoolTo = activePersonTypes.FirePool;

            int indexOffset = 0; // Смещение индекса для спавна пиромантов из-за сжигания других карт
            Dictionary<Card, int> firedCardIndexPair = new Dictionary<Card, int>();
            Card lastPyromancersManuscript = null;
            Card lastCard = null;

            foreach (Card firedCard in cardsInHand)
            {
                int index = _viewRoot.IndexOf(handView, firedCard);
                firedCardIndexPair.Add(firedCard, index);

                if (firedCard.IsPyromancersManuscript)
                {
                    lastPyromancersManuscript = firedCard;
                }

                lastCard = firedCard;
            }

            CallbackHandler lastPyromancersManuscriptFireCallback = null;
            CallbackHandler lastCardFireCallback = null;

            foreach (Card firedCard in cardsInHand)
            {
                int realIndex = firedCardIndexPair[firedCard] + indexOffset;
                Debug.LogWarning($"{nameof(FallenGuardian_FalseChoiceEffect)}: {firedCard.EffectType} index={firedCardIndexPair[firedCard]} realIndex={realIndex}");

                if (lastPyromancersManuscript != null && firedCard == lastPyromancersManuscript)
                {
                    lastPyromancersManuscriptFireCallback = new CallbackHandler();
                    //_transitManager.TransitCard(firedCard, handFrom, firePoolTo, () => lastPyromancersManuscriptFireCallback.Complete(), index: realIndex);
                    _transitManager.TransitCard(firedCard, handFrom, firePoolTo, () => lastPyromancersManuscriptFireCallback.Complete());
                }
                else
                {
                    if (firedCard == lastCard)
                    {
                        lastCardFireCallback = new CallbackHandler();
                        //_transitManager.TransitCard(firedCard, handFrom, firePoolTo, () => lastCardFireCallback.Complete(), index: realIndex);
                        _transitManager.TransitCard(firedCard, handFrom, firePoolTo, () => lastCardFireCallback.Complete());
                    }
                    else
                    {
                        //_transitManager.TransitCard(firedCard, handFrom, firePoolTo, index: realIndex);
                        _transitManager.TransitCard(firedCard, handFrom, firePoolTo);
                    }
                }

                if (firedCard.IsPyromancersManuscript)
                {
                    indexOffset += 1; // -1 за счет минус карты, +2 за счет 2 пиромантов
                }
                else
                {
                    indexOffset -= 1; // -1 за счет минус карты
                }

                await UniTask.WaitForSeconds(0.2f, cancellationToken: Token);
            }

            if (lastCardFireCallback != null)
                await UniTask.WaitUntil(() => lastCardFireCallback.IsComplete, cancellationToken: Token);

            if (lastPyromancersManuscriptFireCallback != null)
                await UniTask.WaitUntil(() => lastPyromancersManuscriptFireCallback.IsComplete, cancellationToken: Token);
        }
    }
}