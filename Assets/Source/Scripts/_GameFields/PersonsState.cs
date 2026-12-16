using GameFields.Persons;
using Tools;

namespace GameFields
{
    public class PersonsState : TowerAttackDisposableClass, IPersonsState
    {
        private Player _player;
        private EnemyAI _enemyAI;

        // public PersonsState(Person active, Person deactive)
        // {
        //     Active = active;
        //     Deactive = deactive;
        // }

        public PersonsState(Player player, EnemyAI enemyAI, bool isPlayerActive)
        {
            _player = player;
            _enemyAI = enemyAI;

            if (isPlayerActive)
            {
                Active = _player;
                Deactive = _enemyAI;
            }
            else
            {
                Active = _enemyAI;
                Deactive = _player;
            }
        }

        public Person Active { get; private set; }
        public Person Deactive { get; private set; }

        protected override void OnDispose()
        {
            _player.Dispose();
            _enemyAI.Dispose();

            _player = null;
            _enemyAI = null;
            Active = null;
            Deactive = null;

            base.OnDispose();
        }

        public void Switch()
        {
            CheckThis();

            Person temp = Active;
            Active = Deactive;
            Deactive = temp;
        }
    }
}