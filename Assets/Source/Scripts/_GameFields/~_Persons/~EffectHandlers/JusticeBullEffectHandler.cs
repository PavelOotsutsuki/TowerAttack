using System.Linq;
using GameFields.Persons.SelectMenues;
using GameFields.Persons.Towers;
using Tools;
using Tools.Settings;

namespace GameFields.Persons.EffectHandlers
{
    public class JusticeBullEffectHandler : TowerAttackDisposableClass
    {
        private const int BorderlineNumber = 25;

        private SelectNumbersList _choicedNumbersPerson; // readonly
        private ICardNumberKeeper _cardNumberKeeper; // readonly

        public JusticeBullEffectHandler(SelectNumbersList choicedNumbersPerson, ICardNumberKeeper cardNumberKeeper)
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

            bool? isLessBordelineNumber = null;

            int minNumber = GameSettings.DefaultCardNumbers.Min();
            int maxNumber = GameSettings.DefaultCardNumbers.Max();

            for (int i = minNumber; i <= maxNumber; i++)
            {
                if (i < BorderlineNumber)
                {
                    if (_cardNumberKeeper.Card.IsSuccessChoice(i))
                    {
                        isLessBordelineNumber = true;
                    }
                }
                else
                {
                    if (_cardNumberKeeper.Card.IsSuccessChoice(i))
                    {
                        isLessBordelineNumber = false;
                    }
                }
            }

            if (isLessBordelineNumber == null)
                throw new System.Exception("Ошибка. Не найдена карта в замке");

            // TODO
            // Хз нужно ли делать Contain на принадлежность i к существующему номеру
            // (если, к примеру, в игре есть номер 26, а потом 28, если передать 27, которого нет, будет ошибка?)
            if (isLessBordelineNumber == false)
            {
                for (int i = minNumber; i < BorderlineNumber; i++)
                {
                    //_choicedNumbersPerson.Add(i, NumberAnimationType.Choice);
                    _choicedNumbersPerson.Add(i);
                }
            }

            if (isLessBordelineNumber == true)
            {
                for (int i = BorderlineNumber + 1; i <= maxNumber; i++)
                {
                    //_choicedNumbersPerson.Add(i, NumberAnimationType.Choice);
                    _choicedNumbersPerson.Add(i);
                }
            }
        }
    }
}