using System;
using System.Collections.Generic;
using Tools;

namespace Cards.Views.BigCardViews.Capabilities
{
    internal class CardCapabilityLookUp : TowerAttackDisposableClass, IData
    {
        private Dictionary<CardCapability, CardCapabilityData> _dataByEnum; // readonly
        private Dictionary<string, string> _textByTag; // readonly

        public CardCapabilityLookUp()
        {
            _dataByEnum = new Dictionary<CardCapability, CardCapabilityData>();
            _textByTag = new Dictionary<string, string>();
        }

        protected override void OnDispose()
        {
            // Закоммичу тк думаю что и без этого освободится
            _dataByEnum = null;
            _textByTag = null;

            base.OnDispose();
        }
        public void Add(CardCapability cardCapability, string tag, string toStringValue,
            string description, string colorTag)
        {
            CheckThis();

            _dataByEnum.Add(cardCapability, new CardCapabilityData(toStringValue, description, colorTag));

            _textByTag.Add(tag, $"<b><color=#{colorTag}>");
            _textByTag.Add($"/{tag}", "</color></b>");
        }

        public bool ContainsTag(string tag)
        {
            CheckThis();

            return _textByTag.ContainsKey(tag);
        }

        public string GetToStringValue(CardCapability cardCapability)
        {
            CheckThis();

            CheckCardCapability(cardCapability);

            return _dataByEnum[cardCapability].ToStringValue;
        }

        public string GetDescription(CardCapability cardCapability)
        {
            CheckThis();

            CheckCardCapability(cardCapability);

            return _dataByEnum[cardCapability].ToStringValue.ToUpper() + ": " + _dataByEnum[cardCapability].Description;
        }

        public string GetTextByTag(string tag)
        {
            CheckThis();

            CheckTag(tag);

            return _textByTag[tag];
        }

        private void CheckCardCapability(CardCapability cardCapability)
        {
            if (_dataByEnum.ContainsKey(cardCapability) == false)
                throw new Exception($"Неизвестный CardCapability: {cardCapability}");
        }

        private void CheckTag(string tag)
        {
            if (_textByTag.ContainsKey(tag) == false)
                throw new Exception($"Неизвестный tag для CardCapability: {tag}");
        }
    }
}