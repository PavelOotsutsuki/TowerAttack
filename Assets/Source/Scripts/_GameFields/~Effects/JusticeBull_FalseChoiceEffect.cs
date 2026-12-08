using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons;

namespace GameFields.Effects
{
    public class JusticeBull_FalseChoiceEffect : Effect
    {
        //private const int CountTurns = 2;
        private Person _activePerson; // readonly
        private Card _card; // readonly

        public JusticeBull_FalseChoiceEffect(EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _card = data.CardEffectData.Card;

            Play();
        }

        protected override string GetName() => nameof(JusticeBull_FalseChoiceEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _card = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Быка правосудия(2.0) закончен");
        //}

        protected override UniTask OnPlaying()
        {
            _activePerson.ActivateSkipTurns(_card);

            return UniTask.CompletedTask;
        }
    }
}