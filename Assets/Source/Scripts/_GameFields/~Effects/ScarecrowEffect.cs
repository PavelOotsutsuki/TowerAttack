using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons;

namespace GameFields.Effects
{
    public class ScarecrowEffect : Effect
    {
        private const int CountUsed = 1;

        private Person _deactivePerson; // readonly
        private Card _card; // readonly

        public ScarecrowEffect(Person deactivePerson, EffectData data) : base(data)
        {
            _deactivePerson = deactivePerson;
            _card = data.CardEffectData.Card;

            Play();
        }

        protected override string GetName() => nameof(ScarecrowEffect);

        protected override void OnDispose()
        {
            _deactivePerson = null;
            _card = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Чучела закончен");
        //}

        protected override UniTask OnPlaying()
        {
            _deactivePerson.ActivateScarecrowEffect(CountUsed, _card);
            return UniTask.CompletedTask;
        }
    }
}