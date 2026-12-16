using Cards;
using Cards.AiLogics;
using Cards.Effects;
using GameFields.Effects;
using Servers;
using Tools;

namespace GameFields.Persons
{
    public class PersonEffect : TowerAttackDisposableClass, IReadOnlyPersonEffect
    {
        private CardEffectConfigPair _cardEffectConfigPair; // readonly
        private Effect _effect; // readonly
        private EffectDuration _effectDuration; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly
        private readonly bool _isPlayersEffect;

        // private string _testCardEffectType;

        public PersonEffect(Effect effect, EffectDuration effectDuration, CardEffectConfigPair cardEffectConfigPair,
            FightProcessDBManager fightProcessDBManager, bool isPlayersEffect)
        {
            _cardEffectConfigPair = cardEffectConfigPair;
            _effect = effect;
            _fightProcessDBManager = fightProcessDBManager;
            _isPlayersEffect = isPlayersEffect;

            _effectDuration = effectDuration;

            // _testCardEffectType = _cardEffectConfigPair.CardEffectConfig.Type.ToString();
        }

        protected override void OnDispose()
        {
            _effect = null;
            _effectDuration = null;
            _fightProcessDBManager = null;
            _cardEffectConfigPair = null;

            base.OnDispose();
        }

        public Card Card
        {
            get
            {
                CheckThis();

                return _cardEffectConfigPair.Card;
            }
        }
        public ICardEffectConfig CardEffectConfig
        {
            get
            {
                CheckThis();

                return _cardEffectConfigPair.CardEffectConfig;
            }
        }
        public Effect Effect
        {
            get
            {
                CheckThis();

                return _effect;
            }
        }

        public CardDataForAiLogic CardDataForAiLogic
        {
            get
            {
                CheckThis();

                return Card.CardDataForAiLogic;
            }
        }

        public void Discard()
        {
            CheckThis();

            _effectDuration.Discard();
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, _isPlayersEffect, Card.LogID, "Forcibly Discard", GetType().Name);

            TryDiscard();
        }

        public void DecreaseCounter()
        {
            CheckThis();

            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, _isPlayersEffect, Card.LogID, $"LEFT ({_effectDuration.Duration}) TURNS", GetType().Name);
            _effectDuration.Decrease();
        }

        public bool TryDiscard()
        {
            CheckThis();

            if (_effectDuration.CanDiscard)
            {
                _effect?.End();
                return true;
            }

            DecreaseCounter();
            return false;
        }
    }
}