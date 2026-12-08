using System;
using System.Threading;
using Cards.Effects;
using Cysharp.Threading.Tasks;
using GameFields.Histories;
using GameFields.Persons;
using GameFields.Persons.EffectHandlers;
using Servers;
using Zenject;

namespace GameFields.Effects
{
    public class DoubleEffect : Effect
    {
        private Func<CardEffectConfigPair, EffectDuration, Effect> _effectCreator; // readonly
        private CardEffectConfigPair _effectConfig; // readonly
        private EffectDuration _effectDuration; // readonly

        public DoubleEffect(Func<CardEffectConfigPair, EffectDuration, Effect> effectCreator, CardEffectConfigPair effectConfig,
            SignalBus bus, EffectDuration effectDuration, PersonEffectsHandlerRoot personEffectsHandlerRoot, HistoryRoot historyRoot,
            Person activePerson, CancellationToken token, FightProcessDBManager fightProcessDBManager) : base(new EffectData(bus, effectConfig.CardEffectData,
                effectDuration, personEffectsHandlerRoot, historyRoot, activePerson, token, fightProcessDBManager, effectConfig.CardEffectConfig.Type), 0f)
        {
            _effectCreator = effectCreator;
            _effectConfig = effectConfig;
            _effectDuration = effectDuration;
            //_callback = callback;

            Play();
        }

        protected override string GetName() => nameof(DoubleEffect);

        protected override void OnDispose()
        {
            _effectCreator = null;
            _effectConfig = null;
            _effectDuration = null;

            base.OnDispose();
        }

        protected override async UniTask OnPlaying()
        {
            //Effect effect1 = _effectCreator.Invoke(_effectConfig, _callback);
            using (Effect effect1 = _effectCreator.Invoke(_effectConfig, _effectDuration))
            {
                await UniTask.WaitUntil(() => effect1.IsComplete, cancellationToken: Token);
            }

            //Effect effect2 = _effectCreator.Invoke(_effectConfig, _callback);
            using (Effect effect2 = _effectCreator.Invoke(_effectConfig, _effectDuration))
            {
                await UniTask.WaitUntil(() => effect2.IsComplete, cancellationToken: Token);
            }
        }

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("DoubleEffect completed");
        //}
    }
}