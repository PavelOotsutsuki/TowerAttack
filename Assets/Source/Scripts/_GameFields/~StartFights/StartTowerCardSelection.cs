using Tools;
using GameFields.Persons.Towers;
using System.Threading;
using GameFields.Persons;

namespace GameFields.StartFights
{
    public abstract class StartTowerCardSelection : TowerAttackDisposableClass, ICompletable, IPersonObject//, IDisposable
    {
        protected ITowerCardSeatable Tower; // readonly

        public bool IsComplete { get { CheckThis(); return Tower.HasFreeSeat == false; } }

        public StartTowerCardSelection(Tower tower)
        {
            Tower = tower;
        }

        protected override void OnDispose()
        {
            Tower = null;

            base.OnDispose();
        }

        public abstract void StartProcess(CancellationToken token);
    }
}