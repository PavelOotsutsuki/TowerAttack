using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons;

namespace GameFields.Effects
{
    public class PyromancerEffect : Effect
    {
        private Person _deactivePerson; // readonly
        private Card _card; // readonly

        public PyromancerEffect(Person deactivePerson, EffectData data) : base(data)
        {
            _deactivePerson = deactivePerson;
            _card = data.CardEffectData.Card;

            Play();
        }

        protected override string GetName() => nameof(PyromancerEffect);

        protected override void OnDispose()
        {
            _deactivePerson = null;
            _card = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Пироманта закончен");
        //}

        protected override UniTask OnPlaying()
        {
            _deactivePerson.ActivateFireDraw(_card);
            return UniTask.CompletedTask;
        }
    }
}