using System;

namespace Tools
{
    public abstract class Disposable : IDisposable
    {
        public abstract void Dispose();
    }
}