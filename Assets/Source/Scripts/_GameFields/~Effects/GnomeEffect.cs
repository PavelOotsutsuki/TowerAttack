using Cysharp.Threading.Tasks;
using GameFields.Persons;

namespace GameFields.Effects
{
    public abstract class GnomeEffect : Effect
    {
        private Person _activePerson; // readonly

        public GnomeEffect(EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;

            Play();
        }

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Гнома закончен");
        //}
        protected override void OnDispose()
        {
            _activePerson = null;

            base.OnDispose();
        }

        protected override async UniTask OnPlaying()
        {
            bool endGmoneSearch = false;

            if (_activePerson.TryActivateGnomeEffect(out int countNumbers))
            {
                _activePerson.ChoiceActivate(countNumbers, () => endGmoneSearch = true);
                await UniTask.WaitUntil(() => endGmoneSearch, cancellationToken: Token);
            }
        }
    }
}