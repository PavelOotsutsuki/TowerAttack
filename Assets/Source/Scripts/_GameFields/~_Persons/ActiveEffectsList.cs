using System.Collections.Generic;
using System.Linq;
using Cards;
using Tools;

namespace GameFields.Persons
{
    public class ActiveEffectsList : TowerAttackDisposableClass // класс классный, но НЕ ИСПОЛЬЗУЕТСЯ
    {
        private List<PersonEffect> _activeEffects; // readonly

        public ActiveEffectsList()
        {
            _activeEffects = new List<PersonEffect>();
        }

        protected override void OnDispose()
        {
            _activeEffects = null;

            base.OnDispose();
        }

        public void Add(PersonEffect personEffect)
        {
            CheckThis();

            _activeEffects.Add(personEffect);
        }

        public void OnEndTurn()
        {
            CheckThis();

            foreach (PersonEffect personEffect in _activeEffects)
            {
                personEffect.DecreaseCounter();
            }
        }

        public void Discard(Card card)
        {
            CheckThis();

            PersonEffect personEffect = _activeEffects.FirstOrDefault(pf => pf.Card == card);

            if (personEffect == null)
                throw new System.Exception("Попытка убрать карту которой нет");

            _activeEffects.Remove(personEffect);
            personEffect.Discard();
        }

        public IReadOnlyList<PersonEffect> TryDiscard()
        {
            CheckThis();

            if (_activeEffects.Count <= 0)
                return null;

            List<PersonEffect> personEffectsCopy = new List<PersonEffect>();

            foreach (PersonEffect personEffect in _activeEffects)
            {
                if (personEffect.TryDiscard())
                {
                    personEffectsCopy.Add(personEffect);
                }
            }

            if (personEffectsCopy.Count == 0)
                return null;

            foreach (PersonEffect personEffect in personEffectsCopy)
            {
                _activeEffects.Remove(personEffect);
            }

            return personEffectsCopy;
        } 
    }
}