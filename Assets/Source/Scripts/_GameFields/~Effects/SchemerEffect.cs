using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons;

namespace GameFields.Effects
{
    public class SchemerEffect : Effect
    {
        private Person _deactivePerson; // readonly
        private Person _activePerson; // readonly
        private Card _card; // readonly

        public SchemerEffect(Person deactivePerson, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _deactivePerson = deactivePerson;
            _card = data.CardEffectData.Card;

            Play();
        }

        protected override void OnDispose()
        {
            _deactivePerson = null;
            _activePerson = null;
            _card = null;

            base.OnDispose();
        }

        protected override string GetName() => nameof(SchemerEffect);

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Шулера закончен");
        //}

        protected override UniTask OnPlaying()
        {
            _deactivePerson.ActivateDoubleEffect(_card);
            _activePerson.ActivateDoubleEffect(_card);
            return UniTask.CompletedTask;
        }
    }
}