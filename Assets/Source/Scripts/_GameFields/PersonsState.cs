using System;
using GameFields.Persons;
using UnityEngine;
using Tools;

namespace GameFields
{
    public class PersonsState : IPersonsState, IDisposable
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

        private bool _isDisposed = false;
        public void Dispose()
        {
            if (_isDisposed)
            {
                Debug.LogError($"Лишний Dispose() {GetType().Name}-а");
                return;
            }

            _isDisposed = true;
            _player.Dispose();
            _enemyAI.Dispose();

            _player = null;
            _enemyAI = null;
            Active = null;
            Deactive = null;
            Debug.Log($"Dispose: {GetType().Name}");
        }

        public void Switch()
        {
            Person temp = Active;
            Active = Deactive;
            Deactive = temp;
        }
    }
}