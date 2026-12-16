using System.Linq;
using GameFields.Persons.SelectMenues;
using GameFields.Persons.Towers;
using Tools;
using Tools.Settings;

namespace GameFields.Persons.EffectHandlers
{
    public class FallenGuardianEffectHandler : TowerAttackDisposableClass
    {
        private SelectNumbersList _choicedNumbersPerson; // readonly
        private ICardNumberKeeper _cardNumberKeeper; // readonly

        public FallenGuardianEffectHandler(SelectNumbersList choicedNumbersPerson, ICardNumberKeeper cardNumberKeeper)
        {
            _choicedNumbersPerson = choicedNumbersPerson;
            _cardNumberKeeper = cardNumberKeeper;
        }

        protected override void OnDispose()
        {
            _choicedNumbersPerson = null;
            _cardNumberKeeper = null;

            base.OnDispose();
        }

        public void Activate() // Такой тупой алгоритм чтобы читеры не догадались
        {
            CheckThis();

            bool? isOdd = null;

            int minNumber = GameSettings.DefaultCardNumbers.Min();
            int maxNumber = GameSettings.DefaultCardNumbers.Max();

            for (int i = minNumber; i <= maxNumber; i++)
            {
                if (i % 2 == 1)
                {
                    if (_cardNumberKeeper.Card.IsSuccessChoice(i))
                    {
                        isOdd = true;
                    }
                }
                else
                {
                    if (_cardNumberKeeper.Card.IsSuccessChoice(i))
                    {
                        isOdd = false;
                    }
                }
            }

            if (isOdd == null)
                throw new System.Exception("Ошибка. Не найдена карта в замке");

            // TODO
            // Хз нужно ли делать Contain на принадлежность i к существующему номеру
            // (если, к примеру, в игре есть номер 26, а потом 28, если передать 27, которого нет будет ошибка?)
            if (isOdd == false)
            {
                for (int i = minNumber; i <= maxNumber; i++)
                {
                    if (i % 2 == 1)
                        //_choicedNumbersPerson.Add(i, NumberAnimationType.Choice);
                        _choicedNumbersPerson.Add(i);
                }
            }

            if (isOdd == true)
            {
                for (int i = minNumber; i <= maxNumber; i++)
                {
                    if (i % 2 == 0)
                        //_choicedNumbersPerson.Add(i, NumberAnimationType.Choice);
                        _choicedNumbersPerson.Add(i);
                }
            }
        }
    }
}