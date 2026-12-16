using System;
using Tools;

namespace GameFields.Persons.SelectMenues
{
    public interface ISelectResultHandler : ICompletable, IDisposable
    {
        void SetResult(SetSelectResultData data);
    }
}