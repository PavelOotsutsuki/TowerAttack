using Cards;
using GameFields.Persons;
using GameFields.Persons.DrawCards;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Servers;

namespace GameFields.Effects
{
    public class CursedMailmanEffect : Effect
    {
        private readonly int _countDrawCards = 2;

        private IDrawCardManager _drawCardManager; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly

        public CursedMailmanEffect(Person deactivePerson, EffectData data) : base(data)
        {
            _drawCardManager = deactivePerson;
            _fightProcessDBManager = data.FightProcessDBManager;

            Play();
        }

        protected override string GetName() => nameof(CursedMailmanEffect);

        protected override void OnDispose()
        {
            _drawCardManager = null;
            _fightProcessDBManager = null;

            base.OnDispose();
        }
        
        protected override async UniTask OnPlaying()
        {
            bool isContinue = false;

            List<Card> cards = _drawCardManager?.DrawCards(_countDrawCards, Token, () => isContinue = true);

            foreach (Card card in cards)
            {
                card.SetCurseMode();
                _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, card.LogID, "BECOME CURSED", "CARD");
            }

            await UniTask.WaitUntil(() => isContinue, cancellationToken: Token);
        }

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("End Проклятого почтальона effect");
        //}
    }
}