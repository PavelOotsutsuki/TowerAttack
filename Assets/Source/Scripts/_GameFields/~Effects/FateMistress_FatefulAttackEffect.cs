using System;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Persons;
using Tools;
using UnityEngine;
using Tools;

namespace GameFields.Effects
{
    public class FateMistress_FatefulAttackEffect : Effect
    {
        private Person _activePerson; // readonly
        private CardLocationViewRoot _viewRoot; // readonly
        private LoseActionsRoot _loseActionsRoot; // readonly
        private ViewTransitTypesRoot _typesRoot; // readonly

        public FateMistress_FatefulAttackEffect(LoseActionsRoot loseActionsRoot, CardLocationViewRoot viewRoot,
            ViewTransitTypesRoot typesRoot, EffectData data) : base(data)
        {
            _activePerson = data.ActivePerson;
            _loseActionsRoot = loseActionsRoot;
            _viewRoot = viewRoot;
            _typesRoot = typesRoot;

            Play();
        }

        protected override string GetName() => nameof(FateMistress_FatefulAttackEffect);

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Судьбоносный удар закончен");
        //}
        public override void Dispose()
        {
            base.Dispose();

            _activePerson = null;
            _viewRoot = null;
            _loseActionsRoot = null;
            _typesRoot = null;
        }

        protected override async UniTask OnPlaying()
        {
            try
            {
                bool isEffectComplete = false;

                //ViewType hand = _activePerson is Player ? ViewType.HandPlayer : ViewType.HandAI;
                //ViewType hand = ViewTransitTypeConverter.GetPersonHandViewType(_activePerson, true);
                ViewType handView = _typesRoot.GetPersonTypes(_activePerson).Hand.ViewType;
                int countCards = _viewRoot.GetAllCards(handView).Count();

                if (countCards == 0)
                {
                    CompleteEffect();
                    return;
                }

                _activePerson.AttackActivate(countCards, CompleteEffect);
                // await UniTask.WaitUntil(() => isEffectComplete, cancellationToken: Token);
                await UniTask.WaitUntil(() => isEffectComplete, cancellationToken: Token);
                //yield return new WaitUntil(() => isEffectComplete); // Спойлер - никогда
                Debug.Log("Закончился OnPlaying FateMistress");
            }
            catch (OperationCanceledException)
            {
                Debug.Log($"ОТМЕНА ТОКЕНА: {MethodBase.GetCurrentMethod().DeclaringType.Name}: {GetType().Name}");
            }
        }

        private void CompleteEffect()
        {
            _loseActionsRoot.Capitulate(_activePerson, new CancellationTokenData(Token));
            //_isEffectComplete = true;
        }
    }
}