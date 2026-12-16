using System;
using Tools.Utils.Orthographyes;

namespace GameFields.Persons.SelectMenues
{
    public class DefaultSelectMenuLabelTextLogic : SelectMenuLabelTextLogic
    {
        private Func<int> _needForActivateGetter; // readonly

        public DefaultSelectMenuLabelTextLogic(Func<int> needForActivateGetter) : base()
        {
            _needForActivateGetter = needForActivateGetter;
        }

        protected override void OnDispose()
        {
            _needForActivateGetter = null;

            base.OnDispose();
        }

        public override string CreateLabelText()
        {
            CheckThis();

            int needForActivate = _needForActivateGetter.Invoke();

            string labelText = "Выберите " + needForActivate.ToString() + " ";

            labelText += Orthography.GetWordByNumber(WordType.NUMBERS, needForActivate);

            return labelText;
        }
    }
}