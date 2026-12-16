using Cards.DependencyInterlayers;

namespace GameFields.Persons.Tables
{
    public class CardPlayingZonePlayer : CardPlayingZone, ITableDrop, ITableActivator
    {
        private bool _canPlay = false;

        public bool CanPlay { get { CheckThis(); return _canPlay; } }

        void ITableActivator.Activate()
        {
            CheckThis();

            _canPlay = true;
        }

        void ITableActivator.Deactivate()
        {
            CheckThis();

            _canPlay = false;
        }
    }
}