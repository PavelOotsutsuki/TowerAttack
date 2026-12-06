using System;
using Cards;
using Cards.AiLogics;
using Cards.Effects;
using GameFields.Effects;
using Servers;
using UnityEngine;
using Tools;

namespace GameFields.Persons
{
    public class PersonEffect : IReadOnlyPersonEffect, IDisposable
    {
        private CardEffectConfigPair _cardEffectConfigPair; // readonly
        private Effect _effect; // readonly
        private EffectDuration _effectDuration; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly
        private readonly bool _isPlayersEffect;

        private string _testCardEffectType;

        private bool _isDisposed = false;

        public PersonEffect(Effect effect, EffectDuration effectDuration, CardEffectConfigPair cardEffectConfigPair,
            FightProcessDBManager fightProcessDBManager, bool isPlayersEffect)
        {
            _cardEffectConfigPair = cardEffectConfigPair;
            _effect = effect;
            _fightProcessDBManager = fightProcessDBManager;
            _isPlayersEffect = isPlayersEffect;

            _effectDuration = effectDuration;

            _testCardEffectType = _cardEffectConfigPair.CardEffectConfig.Type.ToString();
        }
        ~PersonEffect()
        {
            Debug.Log($"Desctructor: {GetType().Name} {_testCardEffectType}");
        }

        public Card Card
        {
            get
            {
                if (_isDisposed)
                    throw new Exception($"Объект {GetType().Name} is Disposed!");

                return _cardEffectConfigPair.Card;
            }
        }
        public ICardEffectConfig CardEffectConfig
        {
            get
            {
                if (_isDisposed)
                    throw new Exception($"Объект {GetType().Name} is Disposed!");

                return _cardEffectConfigPair.CardEffectConfig;
            }
        }
        public Effect Effect
        {
            get
            {
                if (_isDisposed)
                    throw new Exception($"Объект {GetType().Name} is Disposed!");

                return _effect;
            }
        }

        public CardDataForAiLogic CardDataForAiLogic
        {
            get
            {
                if (_isDisposed)
                    throw new Exception($"Объект {GetType().Name} is Disposed!");

                return Card.CardDataForAiLogic;
            }
        }

        public void Discard()
        {
            if (_isDisposed)
                throw new Exception($"Объект {GetType().Name} is Disposed!");

            _effectDuration.Discard();
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, _isPlayersEffect, Card.LogID, "Forcibly Discard", GetType().Name);

            TryDiscard();
        }

        public void DecreaseCounter()
        {
            if (_isDisposed)
                throw new Exception($"Объект {GetType().Name} is Disposed!");

            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, _isPlayersEffect, Card.LogID, $"LEFT ({_effectDuration.Duration}) TURNS", GetType().Name);
            _effectDuration.Decrease();
        }

        public bool TryDiscard()
        {
            if (_isDisposed)
                throw new Exception($"Объект {GetType().Name} is Disposed!");

            if (_effectDuration.CanDiscard)
            {
                _effect?.End();
                return true;
            }

            DecreaseCounter();
            return false;
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                Debug.LogError($"Лишний Dispose() {GetType().Name}-а");
                return;
            }

            _isDisposed = true;
            Debug.Log($"Dispose: {GetType().Name}() {_testCardEffectType}");

            _effect = null;
            _effectDuration = null;
            _fightProcessDBManager = null;
            _cardEffectConfigPair = null;
        }
    }
}