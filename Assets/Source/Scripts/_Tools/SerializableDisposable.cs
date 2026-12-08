using System;

namespace Tools
{
    [Serializable]
    public abstract class SerializableDisposable : IDisposable
    {
        public abstract void Dispose();
    }
}