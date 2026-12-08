using System.Linq;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Persons;

namespace GameFields.Effects
{
    public class CowsHerdEffect : Effect
    {
        private const int DefaultValueAttack = 2;
        private const int BonusByEffect = 1;

        private Person _activePerson; // readonly
        private CardLocationViewRoot _viewRoot; // readonly

        public CowsHerdEffect(CardLocationViewRoot viewRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _viewRoot = viewRoot;

            Play();
        }

        protected override string GetName() => nameof(CowsHerdEffect);

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Стадо коров закончен");
        //}
        protected override void OnDispose()
        {
            _activePerson = null;
            _viewRoot = null;

            base.OnDispose();
        }

        protected override async UniTask OnPlaying()
        {
            bool endPlayingAttack = false;

            int countAttack = DefaultValueAttack;
            int countCardsInTable = _viewRoot.GetAllCards(ViewType.TableAI).Count() + _viewRoot.GetAllCards(ViewType.TablePlayer).Count();

            if (countCardsInTable > 1) // 1 - потому что эта карта уже разыграна и тоже видна на столе
                countAttack += BonusByEffect;

            _activePerson.AttackActivate(countAttack, () => endPlayingAttack = true);
            await UniTask.WaitUntil(() => endPlayingAttack, cancellationToken: Token);
        }
    }
}