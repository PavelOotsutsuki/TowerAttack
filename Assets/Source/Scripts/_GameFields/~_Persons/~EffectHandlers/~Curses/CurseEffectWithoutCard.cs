using Servers;
using Tools;

namespace GameFields.Persons.EffectHandlers.Curses
{
    public class CurseEffectWithoutCard : TowerAttackDisposableClass
    {
        private FightProcessDBManager _fightProcessDBManager; // readonly
        private readonly bool _isPlayersEffect;

        private int _countTurns;

        public CurseEffectWithoutCard(int countTurns, FightProcessDBManager fightProcessDBManager, bool isPlayersEffect)
        {
            _countTurns = countTurns;
            _fightProcessDBManager = fightProcessDBManager;
            _isPlayersEffect = isPlayersEffect;
        }

        protected override void OnDispose()
        {
            _fightProcessDBManager = null;
            
            base.OnDispose();
        }

        public bool CanBeDestroy { get { CheckThis(); return _countTurns <= 0; } }

        public void NextTurn()
        {
            CheckThis();

            _countTurns--;
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, _isPlayersEffect, null, $"LEFT ({_countTurns}) TURNS", GetType().Name);
        }
    }
}