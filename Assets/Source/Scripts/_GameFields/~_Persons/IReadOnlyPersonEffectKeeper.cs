using Cards.AiLogics;
using Cards.Effects;

namespace GameFields.Persons
{
    public interface IReadOnlyPersonEffectKeeper
    {
        // public IReadOnlyPersonEffect PersonEffect { get; }
        public ICardEffectConfig LastEffect { get; }
        public CardDataForAiLogic CardDataForAiLogic { get; }
    }
}