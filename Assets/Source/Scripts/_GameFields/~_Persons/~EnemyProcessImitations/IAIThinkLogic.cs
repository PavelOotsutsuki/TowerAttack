using System;
using Cards;

namespace GameFields.Persons.EnemyProcessImitations
{
    public interface IAIThinkLogic : IDisposable
    {
        public CapabilityProbability FindActionType(Card workCard);
    }
}