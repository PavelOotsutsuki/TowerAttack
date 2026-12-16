using System.Collections.Generic;
using Tools;

namespace GameFields.Persons.SelectMenues
{
    public class LastSelectedNumbersWatcher : TowerAttackDisposableClass
    {
        private IEnumerable<int> _lastSelectedNumbers;

        public LastSelectedNumbersWatcher()
        {
            _lastSelectedNumbers = new List<int> { };
        }

        protected override void OnDispose()
        {
            _lastSelectedNumbers = null;
            
            base.OnDispose();
        }

        internal void SetNumbers(IEnumerable<int> numbers)
        {
            CheckThis();

            _lastSelectedNumbers = numbers;
        }

        public IEnumerable<int> LastSelectedNumbers { get { CheckThis(); return _lastSelectedNumbers; } }
    }
}