using System.Collections.Generic;
using Cards;
using Servers;

namespace GameFields.Persons.EffectHandlers
{
    public class SkipTurnEffectHandler : EffectHandler, IEffectHandlerActiveWatcher, ILengthyEffectHandler
    {
        private List<Card> _effectedCards; // readonly

        public SkipTurnEffectHandler(FightProcessDBManager fightProcessDBManager, bool isPlayersObject) : base(fightProcessDBManager, isPlayersObject)
        {
            _effectedCards = new List<Card>();
        }

        protected override void OnDispose()
        {
            _effectedCards = null;
            
            base.OnDispose();
        }

        public bool IsActive { get { CheckThis(); return _effectedCards.Count > 0; } }

        public void Activate(Card card)
        {
            CheckThis();

            if (_effectedCards.Contains(card))
                return;

            _effectedCards.Add(card);
            FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, card.LogID, "ADD", GetType().Name);

            if (_effectedCards.Count == 1)
                FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, null, "ACTIVATE", GetType().Name);
        }

        public void EndEffect(Card card)
        {
            CheckThis();

            if (_effectedCards.Contains(card))
            {
                _effectedCards.Remove(card);
                FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, card.LogID, "REMOVE", GetType().Name);

                if (_effectedCards.Count == 0)
                    FightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersObject, null, "DEACTIVATE", GetType().Name);
            }
        }
    }
}