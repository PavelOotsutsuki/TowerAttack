using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.Persons.SelectMenues;
using Servers;
using Tools;

namespace GameFields.Persons.EffectHandlers.FatesInevitabilities
{
    public class FatesInevitabilityHandler : EffectHandler, IEffectHandlerActiveWatcher, ILengthyEffectHandler
    {
        private LoseActions _loseActions; // readonly
        private ISelectMenuActivator _attackMenu; // readonly
        private List<FatesInevitabilityHandlerEffect> _activeEffects; // readonly

        public FatesInevitabilityHandler(LoseActions loseActions, ISelectMenuActivator attackMenu,
            FightProcessDBManager fightProcessDBManager, bool isPlayersObject) : base(fightProcessDBManager, isPlayersObject)
        {
            _loseActions = loseActions;
            _attackMenu = attackMenu;

            _activeEffects = new List<FatesInevitabilityHandlerEffect>();
        }

        protected override void OnDispose()
        {
            if (_activeEffects != null)
            {
                if (_activeEffects.Count > 0)
                {
                    foreach (FatesInevitabilityHandlerEffect activeEffect in _activeEffects)
                    {
                        activeEffect.Dispose();
                    }
                }
            }

            _loseActions = null;
            _attackMenu = null;
            _activeEffects = null;

            base.OnDispose();
        }

        public bool IsActive { get { CheckThis(); return _activeEffects.Count > 0; } }

        public void BeforeEndTurn(CallbackHandler callbackHandler, CancellationToken token)
        {
            CheckThis();

            Attacking(callbackHandler, token).Forget();
        }

        public void Activate(Card card, int countTurns)
        {
            CheckThis();
            //if (_activeEffects.Any(e => e.Card == card))
            //    return;

            FatesInevitabilityHandlerEffect fatesInevitabilityHandlerEffect = new FatesInevitabilityHandlerEffect(card, countTurns);
            _activeEffects.Add(fatesInevitabilityHandlerEffect);
            FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, card.LogID, "ADD", GetType().Name);
            FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, _activeEffects.Count.ToString(), "COUNT EFFECTS", GetType().Name);
        }

        public void EndEffect(Card card)
        {
            CheckThis();

            IEnumerable<FatesInevitabilityHandlerEffect> findedEffects = _activeEffects.Where(e => e.Card == card);
            List<FatesInevitabilityHandlerEffect> removedEffects = new List<FatesInevitabilityHandlerEffect>();

            foreach (FatesInevitabilityHandlerEffect findedEffect in findedEffects)
            {
                removedEffects.Add(findedEffect);
            }

            foreach (FatesInevitabilityHandlerEffect removedEffect in removedEffects)
            {
                _activeEffects.Remove(removedEffect);
                removedEffect.Dispose();
                FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, card.LogID, "REMOVE", GetType().Name);
                FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, _activeEffects.Count.ToString(), "COUNT EFFECTS", GetType().Name);
            }

            //if (_activeEffects.Any(e => e.Card == card))
            //{
            //    findedEffects = _activeEffects.Where(e => e.Card == card);

            //    foreach (FateInevitabilityHandlerEffect findedEffect in findedEffects)
            //    {
            //        _activeEffects.Remove(findedEffect);
            //    }
            //}
        }

        private async UniTask Attacking(CallbackHandler callbackHandler, CancellationToken token)
        {
            if (_activeEffects.Count > 0)
            {
                int countAttack = _activeEffects.Count(e => e.CanActivate());

                for (int i = 0; i < _activeEffects.Count; i++)
                {
                    _activeEffects[i].Next();
                }

                if (countAttack > 0)
                {
                    SelectMenuActivateData data = new SelectMenuActivateData(countAttack);
                    _attackMenu.Activate(data);

                    await UniTask.WaitUntil(() => _attackMenu.IsComplete, cancellationToken: token);
                }

                if (_activeEffects.Any(e => e.IsReadyToDestroy()))
                {
                    CancellationTokenData cancellationTokenData = new CancellationTokenData(token);
                    _loseActions.Activate(cancellationTokenData);
                }
                else
                {
                    callbackHandler.Complete();
                }
            }
            else
            {
                callbackHandler.Complete();
            }
        }
    }
}