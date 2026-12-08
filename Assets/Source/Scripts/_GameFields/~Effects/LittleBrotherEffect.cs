using Cysharp.Threading.Tasks;
using GameFields.Persons;
using GameFields.Persons.DrawCards;
using GameFields.Persons.EffectHandlers.Brothers;

namespace GameFields.Effects
{
    public class LittleBrotherEffect : Effect
    {
        private const int StartValue = 1;
        private const int UpgradeCount = 1;

        private Person _activePerson; // readonly
        private IDrawCardManager _drawCardManager; // readonly
        private BrothersEffectHandlerRoot _brothersEffectHandlerRoot; // readonly

        public LittleBrotherEffect(BrothersEffectHandlerRoot brothersEffectHandlerRoot, EffectData data)
            : base(data)
        {
            _activePerson = data.ActivePerson;
            _drawCardManager = data.ActivePerson;
            _brothersEffectHandlerRoot = brothersEffectHandlerRoot;

            Play();
        }

        protected override string GetName() => nameof(LittleBrotherEffect);

        protected override void OnDispose()
        {
            _activePerson = null;
            _drawCardManager = null;
            _brothersEffectHandlerRoot = null;

            base.OnDispose();
        }
        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Малого брата закончен");
        //}

        protected override async UniTask OnPlaying()
        {
            bool isDraw = false;
            int countCards = _activePerson.BrothersCounter;
            _drawCardManager.DrawCards(StartValue + countCards, Token, () => isDraw = true);

            await UniTask.WaitUntil(() => isDraw, cancellationToken: Token);

            _brothersEffectHandlerRoot.Upgrade(UpgradeCount);
        }
    }
}