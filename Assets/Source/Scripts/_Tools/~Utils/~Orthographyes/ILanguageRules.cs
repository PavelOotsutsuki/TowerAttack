using System;

namespace Tools.Utils.Orthographyes
{
    public interface ILanguageRules : IDisposable
    {
        public string GetWordByNumber(WordType wordType, int number);
        public string GetStringByNumber(int number);
    }
}