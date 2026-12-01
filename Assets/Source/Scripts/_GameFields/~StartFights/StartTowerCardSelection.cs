using Tools;
using GameFields.Persons.Towers;
using System.Threading;
using GameFields.Persons;

namespace GameFields.StartFights
{
    public abstract class StartTowerCardSelection : ICompletable, IPersonObject//, IDisposable
    {
        protected ITowerCardSeatable Tower; // readonly

        public bool IsComplete => Tower.HasFreeSeat == false;

        public StartTowerCardSelection(Tower tower)
        {
            Tower = tower;
        }

        public abstract void StartProcess(CancellationToken token);

        // public virtual void Dispose()
        // {
        //     Tower = null;
        // }
    }
}