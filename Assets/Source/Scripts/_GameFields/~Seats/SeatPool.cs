using UnityEngine;
using Tools;
using System.Collections.Generic;
using Zenject;
using Servers;

namespace GameFields.Seats
{
    public class SeatPool : TowerAttackMonoBehaviour
    {
        private const int CountExtraObjects = 500;

        [SerializeField] private Transform _container;
        [SerializeField] private int _countObjects;
        [SerializeField] private Seat _template;
        [Inject] private FightProcessDBManager _fightProcessDBManager;

        private Queue<Seat> _remainingPool; // readonly
        private List<Seat> _usedPool; // readonly

        //private readonly List<Seat> _returnablePool = new List<Seat>();

        public void Init()
        {
            StartInit();

            _remainingPool = new Queue<Seat>();
            _usedPool = new List<Seat>();

            for (int i = 0; i < _countObjects; i++)
            {
                CreateObject();
            }
        }

        protected override void OnBeforeDestroy()
        {
            _container = null;
            _template = null;
            _fightProcessDBManager = null;
            _remainingPool = null;
            _usedPool = null;

            base.OnBeforeDestroy();
        }

        public Seat GetSeat(string owner, bool? isPlayersAction)
        {
            CheckThis();

            if (_remainingPool.Count <= 0)
            {
                AddExtraObjects();
            }

            Seat result = _remainingPool.Dequeue();
            result.gameObject.SetActive(true);
            result.SetOwner(owner, isPlayersAction);
            _usedPool.Add(result);

            //if (_returnablePool.Contains(result))
            //    _returnablePool.Remove(result);

            return result;
        }

        public void ReturnInPool(Seat handSeat)
        {
            CheckThis();

            if (_usedPool.Contains(handSeat))
            {
                handSeat.ReadOnlyTransform.SetParent(_container);
                //_returnablePool.Add(handSeat);
                handSeat.Reset();
                _usedPool.Remove(handSeat);
                _remainingPool.Enqueue(handSeat);
                handSeat.gameObject.SetActive(false);
            }
            else
            {
                Debug.LogError("No contain on pool");
            }
        }

        //public void Collect()
        //{
        //    if (_returnablePool.Count == 0)
        //        return;

        //    foreach (Seat seat in _returnablePool)
        //    {
        //        seat.ReadOnlyTransform.SetParent(_container);
        //    }

        //    _returnablePool.Clear();
        //}

        public void ResetPool()
        {
            CheckThis();

            foreach (Seat handSeat in _usedPool)
            {
                _remainingPool.Enqueue(handSeat);
                handSeat.gameObject.SetActive(false);
            }

            _usedPool.Clear();
        }

        private void AddExtraObjects()
        {
            for (int i = 0; i < CountExtraObjects; i++)
            {
                CreateObject();
            }
        }

        private void CreateObject()
        {
            Seat spawned = Instantiate(_template, _container);
            spawned.Init(_fightProcessDBManager);
            spawned.gameObject.SetActive(false);

            _remainingPool.Enqueue(spawned);
        }
    }
}