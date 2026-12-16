using Servers;
using Tools;

namespace GameFields.Persons.EffectHandlers
{
    public abstract class EffectHandler : TowerAttackDisposableClass
    {
        protected FightProcessDBManager FightProcessDBManager; // readonly
        protected readonly bool IsPlayersObject;

        public EffectHandler(FightProcessDBManager fightProcessDBManager, bool isPlayersObject)
        {
            FightProcessDBManager = fightProcessDBManager;
            IsPlayersObject = isPlayersObject;
        }

        protected override void OnDispose()
        {
            FightProcessDBManager = null;

            base.OnDispose();
        }
    }
}