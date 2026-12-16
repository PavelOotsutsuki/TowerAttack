using GameFields.Persons;
using GameFields.Persons.Discovers;
using System.Collections.Generic;
using System;
using Cards.Effects;
using Cards.Views;
using Cysharp.Threading.Tasks;

namespace GameFields.Effects
{
    public abstract class VariantEffect : Effect
    {
        private Person _activePerson; // readonly
        private VariantCardCreator _variantCardCreator; // readonly
        private Func<EffectType, CardEffectData, EffectDuration, Effect> _effectCreator; // readonly
        private readonly EffectType _effectType;
        private CardEffectData _data; // readonly
        private EffectDuration _effectDuration; // readonly

        public VariantEffect(VariantCardCreator variantCardCreator,
            Func<EffectType, CardEffectData, EffectDuration, Effect> effectCreator, EffectType effectType, EffectData data)
            : base(data, 0f)
        {
            _activePerson = data.ActivePerson;
            _variantCardCreator = variantCardCreator;
            _effectCreator = effectCreator;
            _data = data.CardEffectData;
            _effectDuration = data.EffectDuration;
            _effectType = effectType;

            Play();
        }

        protected override void OnDispose()
        {
            _activePerson = null;
            _variantCardCreator = null;
            _effectCreator = null;
            _data = null;
            _effectDuration = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект ВАРИАНТ окончен");
        //}

        protected override async UniTask OnPlaying()
        {
            IReadOnlyList<VariantCard> variantCards = _variantCardCreator.CreateByEffect(_effectType);

            using DiscoverResult discoverResult = new DiscoverResult();
            _activePerson.DiscoverCards(variantCards, "Выберите эффект", discoverResult);

            await UniTask.WaitUntil(() => discoverResult.IsComplete, cancellationToken: Token);

            VariantCard variantCard = (VariantCard)discoverResult.Result;
            CardEffectConfig effectConfig = variantCard.EffectConfig;

            //Effect realEffect = _effectCreator.Invoke(effectConfig, _callback);
            using Effect realEffect = _effectCreator.Invoke(effectConfig.Type, new CardEffectData(_data.Card, effectConfig.Duration, null),
                _effectDuration);

            foreach (VariantCard variant in variantCards)
            {
                variant.Kill();
            }

            await UniTask.WaitUntil(() => realEffect.IsComplete, cancellationToken: Token); // Ждем конца чтобы спокойно проDispose-ить realEffect
            // Возможно, стоит заменить на Utils.WaitUntilDispose(realEffect, realEffect, Token).Forget();
            // но как будто надо реально подождать когда эффект кончится. Или будет доп задержка, хз
        }
    }
}