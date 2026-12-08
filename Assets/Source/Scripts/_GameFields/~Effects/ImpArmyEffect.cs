using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons;

namespace GameFields.Effects
{
    public class ImpArmyEffect : Effect
    {
        private Person _deactivePerson; // readonly
        private Card _card; // readonly

        public ImpArmyEffect(Person deactivePerson, EffectData data) : base(data)
        {
            _deactivePerson = deactivePerson;
            _card = data.CardEffectData.Card;

            Play();
        }

        protected override string GetName() => nameof(ImpArmyEffect);

        protected override void OnDispose()
        {
            _deactivePerson = null;
            _card = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Армии чертей закончен");
        //}

        protected override UniTask OnPlaying()
        {
            _deactivePerson.AddCurse(_card);
            return UniTask.CompletedTask;
        }
    }
}