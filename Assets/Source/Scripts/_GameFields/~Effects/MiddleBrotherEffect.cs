using Cysharp.Threading.Tasks;
using GameFields.Persons;
using GameFields.Persons.EffectHandlers.Brothers;

namespace GameFields.Effects
{
    public class MiddleBrotherEffect : Effect
    {
        private const int StartValue = 1;
        private const int UpgradeCount = 1;

        private Person _activePerson; // readonly
        private BrothersEffectHandlerRoot _brothersEffectHandlerRoot; // readonly

        public MiddleBrotherEffect(BrothersEffectHandlerRoot brothersEffectHandlerRoot,
            EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _brothersEffectHandlerRoot = brothersEffectHandlerRoot;

            Play();
        }

        protected override string GetName() => nameof(MiddleBrotherEffect);

        public override void Dispose()
        {
            base.Dispose();

            _activePerson = null;
            _brothersEffectHandlerRoot = null;
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Среднего брата закончен");
        //}

        protected override async UniTask OnPlaying()
        {
            bool endAttack = false;

            int countAttack = _activePerson.BrothersCounter;
            _activePerson.AttackActivate(StartValue + countAttack, () => endAttack = true);

            await UniTask.WaitUntil(() => endAttack, cancellationToken: Token);

            _brothersEffectHandlerRoot.Upgrade(UpgradeCount);
        }
    }
}