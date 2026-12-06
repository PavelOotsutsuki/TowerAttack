using System.Collections.Generic;
using Humanizer;

namespace Tools.Utils.Orthographyes
{
    internal class EnglishRules : TowerAttackDisposableClass, ILanguageRules
    {
        private IReadOnlyDictionary<WordType, string> _defaultWords; // readonly

        public EnglishRules()
        {
            _defaultWords = new Dictionary<WordType, string>()
            {
                { WordType.CARDS, "card"},
                { WordType.NUMBERS, "number"}
            };
        }

        protected override void OnDispose()
        {
            _defaultWords = null;

            base.OnDispose();
        }

        public string GetWordByNumber(WordType wordType, int number)
        {
            CheckThis();

            string result = _defaultWords[wordType];

            if (number != 1)
                result += "s";

            return result;
        }

        public string GetStringByNumber(int number)
        {
            CheckThis();

            return number.ToWords();
        }
    }
}