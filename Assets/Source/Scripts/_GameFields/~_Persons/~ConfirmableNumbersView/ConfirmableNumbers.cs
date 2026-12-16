using System;
using System.Collections.Generic;
using System.Linq;
using GameFields.Persons.SelectMenues;
using ModestTree;
using Tools.Settings;
using Tools;

namespace GameFields.Persons.ConfirmableNumbersView
{
    public class ConfirmableNumbers : TowerAttackDisposableClass, INumbersStateWatcher
    {
        private SelectNumbersList _attackedNumbers; // readonly
        private SelectNumbersList _choicedNumbers; // readonly
        private SelectNumbersList _cursedNumbers; // readonly

        //private readonly FightProcessDBManager _fightProcessDBManager;

        private int[] _allNumbers; // readonly
        public event Action OnChanged;

        public ConfirmableNumbers(SelectNumbersList attackedNumbers, SelectNumbersList choicedNumbers,
            SelectNumbersList cursedNumbers)
        {
            _attackedNumbers = attackedNumbers;
            _choicedNumbers = choicedNumbers;
            _cursedNumbers = cursedNumbers;

            //_fightProcessDBManager = fightProcessDBManager;

            _attackedNumbers.OnChanged -= ActionOnChanged;
            _choicedNumbers.OnChanged -= ActionOnChanged;
            _cursedNumbers.OnChanged -= ActionOnChanged;
            _attackedNumbers.OnChanged += ActionOnChanged;
            _choicedNumbers.OnChanged += ActionOnChanged;
            _cursedNumbers.OnChanged += ActionOnChanged;

            _allNumbers = GameSettings.DefaultCardNumbers;
        }

        protected override void OnDispose()
        {
            _attackedNumbers.OnChanged -= ActionOnChanged;
            _choicedNumbers.OnChanged -= ActionOnChanged;
            _cursedNumbers.OnChanged -= ActionOnChanged;

            // Dispose-ить пока было решено в PersonCreator
            _attackedNumbers = null;
            _choicedNumbers = null;
            _cursedNumbers = null;
            _allNumbers = null;
            OnChanged = null;

            base.OnDispose();
        }

        public IEnumerable<int> FreeNumbers { get { CheckThis(); return _allNumbers.Except(FullList.Select(p => p.Key)); } }
        public IEnumerable<int> CheckedNumbers { get { CheckThis(); return FullList.Select(p => p.Key); } }

        public IReadOnlyDictionary<int, NumberAnimationType> FullList
        {
            get
            {
                CheckThis();
                //SelectNumbersList fullList = new SelectNumbersList(null, null);

                //AddRange(fullList, _attackedNumbers.SelectedNumbersStates);
                //AddRange(fullList, _cursedNumbers.SelectedNumbersStates);
                //AddRange(fullList, _choicedNumbers.SelectedNumbersStates);

                //return fullList;

                Dictionary<int, NumberAnimationType> fullList = new Dictionary<int, NumberAnimationType>();

                AddRange(fullList, _attackedNumbers.SelectedNumbersStates, _attackedNumbers.GetNumberAnimationType());
                AddRange(fullList, _cursedNumbers.SelectedNumbersStates, _cursedNumbers.GetNumberAnimationType());
                AddRange(fullList, _choicedNumbers.SelectedNumbersStates, _choicedNumbers.GetNumberAnimationType());

                return fullList;
            }
        }

        public int Count { get { CheckThis(); return FullList.Count; } }

        public void Clear()
        {
            CheckThis();

            _attackedNumbers.Clear();
            _choicedNumbers.Clear();
            _cursedNumbers.Clear();
        }

        private void ActionOnChanged()
        {
            CheckThis();

            OnChanged?.Invoke();
        }

        //private readonly List<IAttackNumber> _acceptNumbers;
        //private readonly List<IChoiceNumber> _choicedNumbers;

        //public ConfirmableNumbers()
        //{
        //    _acceptNumbers = new List<IAttackNumber>();
        //    _choicedNumbers = new List<IChoiceNumber>();
        //}

        //public IReadOnlyList<IAttackNumber> AcceptNumbers => _acceptNumbers;
        //public IReadOnlyList<IChoiceNumber> ChoicedNumbers => _choicedNumbers;

        //public void AddAccept(ISelectNumber attackNumber)
        //{
        //    if (_attackedNumbers.Contains(attackNumber) == false)
        //        _attackedNumbers.Add(attackNumber);
        //}

        //public void AddSelect(ISelectNumber choicedNumber)
        //{
        //    if (_choicedNumbers.Contains(choicedNumber) == false)
        //        _choicedNumbers.Add(choicedNumber);
        //}

        ////public void Remove(IAttackNumber attackNumber)
        ////{
        ////    if (_acceptNumbers.Contains(attackNumber) == false)
        ////        _acceptNumbers.Remove(attackNumber);
        ////}

        //public bool ContainsAccept(int attackNumber)
        //{
        //    return _attackedNumbers.Contains(attackNumber);
        //}

        //public bool ContainsSelect(int choicedNumber)
        //{
        //    return _choicedNumbers.Contains(choicedNumber);
        //}

        public bool Contains(int selectedNumber)
        {
            CheckThis();

            return _choicedNumbers.Contains(selectedNumber) || _attackedNumbers.Contains(selectedNumber) || _cursedNumbers.Contains(selectedNumber);
        }

        private void AddRange(Dictionary<int, NumberAnimationType> addedList, IReadOnlyList<int> clonedList, NumberAnimationType type)
        {
            foreach (int number in clonedList)
            {
                if (addedList.ContainsKey(number) == false)
                {
                    addedList.Add(number, type);
                }
            }
        }
    }
}