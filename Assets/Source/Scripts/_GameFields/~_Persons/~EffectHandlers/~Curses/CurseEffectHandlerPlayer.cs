using GameFields.InformationLabels;
using GameFields.Persons.ConfirmableNumbersView;
using GameFields.Persons.SelectMenues;
using GameFields.Persons.Towers;
using GameFields.Signals;
using Servers;
using Zenject;

namespace GameFields.Persons.EffectHandlers.Curses
{
    public class CurseEffectHandlerPlayer : CurseEffectHandler
    {
        private const string PersonDefaultText = "Наложенное противником проклятье:";

        private InformationLabel _informationLabel; // readonly
        private SignalBus _bus; // readonly

        public CurseEffectHandlerPlayer(ICardNumberKeeper playerTower, InformationLabel informationLabel,
            ConfirmableNumbers confirmableNumbersEnemyAI, SelectNumbersList cursedNumbersEnemyAI, SignalBus bus,
            FightProcessDBManager fightProcessDBManager) : base(playerTower, informationLabel, confirmableNumbersEnemyAI,
                cursedNumbersEnemyAI, fightProcessDBManager, true)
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
            _bus.Fire(new PushStepSignalPlayer(_informationLabel));
        }
    }
}