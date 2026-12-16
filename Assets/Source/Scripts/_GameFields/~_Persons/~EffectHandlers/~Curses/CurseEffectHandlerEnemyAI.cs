using GameFields.InformationLabels;
using GameFields.Persons.ConfirmableNumbersView;
using GameFields.Persons.SelectMenues;
using GameFields.Persons.Towers;
using GameFields.Signals;
using Servers;
using Zenject;

namespace GameFields.Persons.EffectHandlers.Curses
{
    public class CurseEffectHandlerEnemyAI : CurseEffectHandler
    {
        private const string PersonDefaultText = "Наложенное Вами проклятье:";

        private InformationLabel _informationLabel; // readonly
        private SignalBus _bus; // readonly

        public CurseEffectHandlerEnemyAI(ICardNumberKeeper enemyTower, InformationLabel informationLabel,
            ConfirmableNumbers confirmableNumbersPlayer, SelectNumbersList cursedNumbersPlayer, SignalBus bus,
            FightProcessDBManager fightProcessDBManager) : base(enemyTower, informationLabel,
                confirmableNumbersPlayer, cursedNumbersPlayer, fightProcessDBManager, false)
        {
            _informationLabel = informationLabel;
            _bus = bus;
        }

        protected override void OnDispose()
        {
            _informationLabel = null;
            _bus = null;

            base.OnDispose();
        }

        protected override string GetPersonFeature()
        {
            return PersonDefaultText;
        }

        protected override void PushStep()
        {
            _bus.Fire(new PushStepSignalEnemyAI(_informationLabel));
        }
    }
}