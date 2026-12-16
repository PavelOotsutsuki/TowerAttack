using System;
using System.Collections.Generic;
using Tools.Settings;

namespace Tools.Utils.Orthographyes
{
    public static class Orthography
    {
        private static Dictionary<LanguageType, ILanguageRules> _rules;

        private static bool _isDisposed = false;

        static Orthography()
        {
            _rules = new Dictionary<LanguageType, ILanguageRules>();
        }
        public static void Dispose()
        {
            if (Utils.Dispose_Disposable(ref _isDisposed, nameof(Orthography)) == false)
                return;
            // if (_isDisposed)
            // {
            //     Debug.Log($"⚠️ Лишний Dispose() {nameof(Orthography)}-а");
            //     return;
            // }

            // _isDisposed = true;
            // Debug.Log($"☑️ Dispose: {nameof(Orthography)}()");

            foreach (KeyValuePair<LanguageType, ILanguageRules> rule in _rules)
            {
                rule.Value.Dispose();
            }

            // _rules.Clear();
            _rules = null;
        }

        public static string GetWordByNumber(WordType wordType, int number, LanguageType? settedLanguage = null)
        {
            Utils.CheckThis_Disposable(_isDisposed, nameof(Orthography));
            // if (_isDisposed)
            //     throw new Exception($"Объект {nameof(Orthography)} is Disposed!");

            LanguageType language = settedLanguage == null ? GameSettings.Language : settedLanguage.Value;

            if (_rules.ContainsKey(language) == false)
            {
                CreateLanguageRules(language);
            }

            return _rules[language].GetWordByNumber(wordType, number);
        }

        public static string GetStringByNumber(int number, LanguageType? settedLanguage = null)
        {
            Utils.CheckThis_Disposable(_isDisposed, nameof(Orthography));
            // if (_isDisposed)
            //     throw new Exception($"Объект {nameof(Orthography)} is Disposed!");

            LanguageType language = settedLanguage == null ? GameSettings.Language : settedLanguage.Value;

            if (_rules.ContainsKey(language) == false)
            {
                CreateLanguageRules(language);
            }

            return _rules[language].GetStringByNumber(number);
        }

        private static void CreateLanguageRules(LanguageType language)
        {
            switch (language)
            {
                case LanguageType.RU:
                    _rules.Add(language, new RussianRules());
                    break;
                case LanguageType.EN:
                    _rules.Add(language, new EnglishRules());
                    break;
                default:
                    throw new Exception("Неизвестный LanguageType: " + language.ToString());
            }
        }
    }
}