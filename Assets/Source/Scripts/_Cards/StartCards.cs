using System.Collections.Generic;
using Cards.Effects;
using Tools;

namespace Cards
{
    public class StartCards : TowerAttackDisposableClass
    {
        private List<EffectType> _startCardNames; // readonly

        public StartCards(StartCardsType startCardsType)
        {
            _startCardNames = new List<EffectType>();

            switch (startCardsType)
            {
                case StartCardsType.DefaultFiftyCards:
                    CreateDefaultFiftyCards();
                    break;
                default:
                    throw new System.Exception($"Неизвестный StartCardsType: {startCardsType}");
            }
        }

        protected override void OnDispose()
        {
            _startCardNames = null;

            base.OnDispose();
        }

        // public StartCards(DBRoot dBRoot)
        // {
        //     dBRoot
        // }

        public IReadOnlyList<EffectType> StartCardNames { get { CheckThis(); return _startCardNames; } }

        private void CreateDefaultFiftyCards()
        {
            for (int i = 1; i <= 50; i++)
            {
                EffectType cardName = (EffectType)i;
                _startCardNames.Add(cardName);
            }

            #region Проверка лагов Curse
            //for (int i = 1; i <= 10; i++)
            //{
            //    CardName cardName = (CardName)(45);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 5; i++)
            //{
            //    CardName cardName = (CardName)(18);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 4; i++)
            //{
            //    CardName cardName = (CardName)(3);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 11; i++)
            //{
            //    CardName cardName = (CardName)(49);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 5; i++)
            //{
            //    CardName cardName = (CardName)(42);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 5; i++)
            //{
            //    CardName cardName = (CardName)(31);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 7; i++)
            //{
            //    CardName cardName = (CardName)(26);
            //    _startCardNames.Add(cardName);
            //}
            #endregion

            //for (int i = 1; i <= 25; i++)
            //{
            //    CardName cardName = (CardName)(44);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 10; i++)
            //{
            //    CardName cardName = (CardName)(18);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 50; i++)
            //{
            //    CardName cardName = (CardName)(28);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 10; i++)
            //{
            //    CardName cardName = (CardName)(50);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 10; i++)
            //{
            //    CardName cardName = (CardName)(18);
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i <= 10; i++)
            //{
            //    CardName cardName = (CardName)(28);
            //    _startCardNames.Add(cardName);
            //}

            /*
            for (int i = 1; i <= 25; i++)
            {
                CardName cardName = (CardName)42;
                _startCardNames.Add(cardName);
            }

            for (int i = 1; i <= 25; i++)
            {
                CardName cardName = (CardName)25;
                _startCardNames.Add(cardName);
            }
            */

            /*
            for (int i = 1; i <= 40; i++)
            {
                CardName cardName = (CardName)3;
                _startCardNames.Add(cardName);
            }

            for (int i = 1; i <= 20; i++)
            {
                CardName cardName = (CardName)1;
                _startCardNames.Add(cardName);
            }

            for (int i = 1; i <= 10; i++)
            {
                CardName cardName = (CardName)45;
                _startCardNames.Add(cardName);
            }
            */



            //for (int i = 1; i < 100; i++)
            //{
            //    CardName cardName = (CardName)28;
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i < 50; i++)
            //{
            //    CardName cardName = (CardName)50;
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i < 50; i++)
            //{
            //    CardName cardName = (CardName)45;
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i < 10; i++)
            //{
            //    CardName cardName = (CardName)44;
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i < 10; i++)
            //{
            //    CardName cardName = (CardName)23;
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i < 10; i++)
            //{
            //    CardName cardName = (CardName)36;
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i < 10; i++)
            //{
            //    CardName cardName = (CardName)18;
            //    _startCardNames.Add(cardName);
            //}

            //for (int i = 1; i < 20; i++)
            //{
            //    CardName cardName = (CardName)40;
            //    _startCardNames.Add(cardName);
            //}

            #region Test_При_Жыже_Не_Активируются_Сожженые_из_45_пироманты_при_взятии
            // Тест на Player
            /*
            _startCardNames.Add((CardName)45);
            _startCardNames.Add((CardName)1);
            _startCardNames.Add((CardName)3);
            _startCardNames.Add((CardName)3);
            _startCardNames.Add((CardName)40);
            _startCardNames.Add((CardName)3);
            _startCardNames.Add((CardName)40);
            _startCardNames.Add((CardName)40);
            _startCardNames.Add((CardName)40);
            _startCardNames.Add((CardName)3);
            _startCardNames.Add((CardName)1);
            */

            // Тест на Enemy
            /*
            for (int i = 1; i <= 4; i++)
            {
                CardName cardName = (CardName)45;
                _startCardNames.Add(cardName);
            }

            for (int i = 1; i <= 2; i++)
            {
                CardName cardName = (CardName)3;
                _startCardNames.Add(cardName);
            }

            for (int i = 1; i <= 2; i++)
            {
                CardName cardName = (CardName)1;
                _startCardNames.Add(cardName);
            }
            */
            #endregion
        }
    }
}