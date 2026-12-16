using System.Collections.Generic;
using Tools;
using UnityEngine;

namespace GameFields.Persons.SelectMenues.Choices
{
    internal class ResultMessageData : TowerAttackDisposableClass
    {
        private IReadOnlyList<string> _messages; // readonly
        private readonly string _defaultMessage;

        public ResultMessageData(IReadOnlyList<string> messages, string defaultMessage)
        {
            _messages = messages;
            _defaultMessage = defaultMessage;
        }

        protected override void OnDispose()
        {
            _messages = null;

            base.OnDispose();
        }

        public string GetText()
        {
            CheckThis();

            int index = Random.Range(0, _messages.Count);

            return _messages[index] + _defaultMessage;
        }
    }
}