using System;
using System.Linq;
using Cards.Effects;
using GameFields.InformationLabels;
using GameFields.Persons;
using Tools.Settings;
using Random = UnityEngine.Random;

namespace GameFields.Effects
{
    public class FallenGuardian_HeightenedSensesEffect : FallenGuardianVariantEffect
    {
        private Person _deactivePerson; // readonly

        public FallenGuardian_HeightenedSensesEffect(Person deactivePerson, InformationLabel informationLabel,
            Func<EffectType, CardEffectData, EffectDuration, Effect> effectCreator, EffectData data) :
            base(informationLabel, effectCreator, data)
        {
            _deactivePerson = deactivePerson;

            Play();
        }

        protected override string GetName() => nameof(FallenGuardian_HeightenedSensesEffect);

        //public override void End()
        //{
        //    base.End();

        //    Debug.Log("Эффект Падшего Хранителя(1.1) закончен");
        //}

        protected override void OnDispose()
        {
            _deactivePerson = null;

            base.OnDispose();
        }

        protected override bool IsTrueChoice()
        {
            int minNumber = GameSettings.DefaultCardNumbers.Min();
            int maxNumber = GameSettings.DefaultCardNumbers.Max();

            for (int i = minNumber; i <= maxNumber; i++)
            {
                if (i % 2 == 1)
                {
                    if (_deactivePerson.IsSuccessChoiceTowerNumber(i))
                    {
                        i = Random.Range(minNumber, maxNumber + 1); // Чтобы запутать читеров
                        return true;
                    }
                }
            }

            return false;
        }
    }
}