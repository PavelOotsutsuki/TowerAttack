using Cysharp.Threading.Tasks;
using GameFields.Persons;
using Tools;

namespace GameFields.Effects
{
    public class FalsePrinceEffect : Effect
    {
        private Person _activePerson; // readonly

        public FalsePrinceEffect(EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;

            Play();
        }

        protected override string GetName() => nameof(FalsePrinceEffect);

        protected override void OnDispose()
        {
            _activePerson = null;

            base.OnDispose();
        }

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Лжепринца закончен");
        //}
        protected override async UniTask OnPlaying()
        {
            CallbackHandler callbackHandler = new CallbackHandler();

            _activePerson.ActivateFalsePrinceEffect(callbackHandler);
            await UniTask.WaitUntil(() => callbackHandler.IsComplete, cancellationToken: Token);
        }
    }
}