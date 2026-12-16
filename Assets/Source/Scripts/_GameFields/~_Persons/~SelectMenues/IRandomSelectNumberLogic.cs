using System;
using System.Collections.Generic;

namespace GameFields.Persons.SelectMenues
{
    public interface IRandomSelectNumberLogic : IDisposable
    {
        public IReadOnlyList<ISelectNumber> GetSelectedNumbers();
    }
}