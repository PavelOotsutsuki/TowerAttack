using Cards;
using GameFields.Persons.Tables;
using Tools;

namespace GameFields.Persons
{
    public class DiscardManager : TowerAttackDisposableClass, IDiscardManager
    {
        private IDiscardManager _enemyTable; // readonly
        private IDiscardManager _playerTable; // readonly

        public DiscardManager(IDiscardManager tableEnemy, IDiscardManager tablePlayer)
        {
            _enemyTable = tableEnemy;
            _playerTable = tablePlayer;
        }

        protected override void OnDispose()
        {
            _enemyTable = null;
            _playerTable = null;

            base.OnDispose();
        }

        public void Discard(Card card)
        {
            CheckThis();

            if (_enemyTable.HasCard(card))
            {
                _enemyTable.Discard(card);
            }

            if (_playerTable.HasCard(card))
            {
                _playerTable.Discard(card);
            }
        }

        public bool HasCard(Card card)
        {
            CheckThis();

            return _enemyTable.HasCard(card) || _playerTable.HasCard(card);
        }
    }
}