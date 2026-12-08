using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons;

namespace GameFields.Effects
{
    public class FateMistress_FatesInevitabilityEffect : Effect
    {
        private Person _activePerson; // readonly
        private readonly int _duration;
        private Card _card; // readonly

        public FateMistress_FatesInevitabilityEffect(EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _duration = data.CardEffectData.Duration;
            _card = data.CardEffectData.Card;

            Play();
        }

        protected override string GetName() => nameof(FateMistress_FatesInevitabilityEffect);

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Неизбежность судьбы закончен");
        //}

        protected override void OnDispose()
        {
            _activePerson = null;
            _card = null;

            base.OnDispose();
        }
        
        protected override UniTask OnPlaying()
        {
            _activePerson.ActivateFatesInevitability(_card, _duration);
            return UniTask.CompletedTask;
        }
    }
}