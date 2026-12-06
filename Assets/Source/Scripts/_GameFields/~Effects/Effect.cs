using Cysharp.Threading.Tasks;
using Tools;
using Tools.Settings;
using UnityEngine;
using Tools;
using Zenject;
using GameFields.Signals;
using Cards;
using GameFields.Persons.EffectHandlers;
using GameFields.Histories;
using GameFields.Persons;
using System.Threading;
using Servers;
using Cards.Effects;
using System;

namespace GameFields.Effects
{
    public abstract class Effect : ICompletable, IDisposable
    {
        private readonly float _endEffectDelay;
        private Card _card; // readonly
        private SignalBus _bus; // readonly
        private EffectDuration _effectDuration; // readonly
        private PersonEffectsHandlerRoot _personEffectsHandlerRoot; // readonly
        private readonly int _duration;
        private HistoryRoot _historyRoot; // readonly
        private IPersonObject _activePerson; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly
        private readonly EffectType _playedEffectType;

        protected CancellationToken Token;

        public Effect(EffectData data, float endEffectDelay = GameSettings.DefaultEffectDelayBeforeComplete)
        {
            IsComplete = false;

            _endEffectDelay = endEffectDelay;

            _duration = data.CardEffectData.Duration;
            _card = data.CardEffectData.Card;
            _effectDuration = data.EffectDuration;
            _personEffectsHandlerRoot = data.PersonEffectsHandlerRoot;

            _bus = data.Bus;
            _historyRoot = data.HistoryRoot;
            _activePerson = data.ActivePerson;
            _fightProcessDBManager = data.FightProcessDBManager;
            _playedEffectType = data.PlayedEffectType;
            Token = data.FightToken;
        }

        ~Effect()
        {
            Debug.Log($"Desctructor: {GetType().Name}");
        }

        //public int Duration => _duration;
        public bool IsComplete { get; private set; }

        protected bool? IsPlayersAction => _activePerson is IPlayerObject ? true : _activePerson is IEnemyAIObject ? false : null;

        public void End()
        {
            _bus.Fire(new DiscardCardsSignal(_card, Token));
            _personEffectsHandlerRoot.EndEffect(_card);

            Dispose();
        }
        public virtual void Dispose()
        {
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, GetType().Name, "END", "EFFECT");
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, _card.EffectConfig.Type.ToString(), "END", "ORIGINAL_EFFECTTYPE");
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, _playedEffectType.ToString(), "END", "PLAYED_EFFECTTYPE");
            HistoryData historyData = new HistoryData(_activePerson, GetEndHistoryMsg(), new HistoryCardData(_card));
            _historyRoot.AddMsg(historyData);

            _card = null;
            _bus = null;
            _effectDuration = null;
            _personEffectsHandlerRoot = null;
            _historyRoot = null;
            _activePerson = null;
            _fightProcessDBManager = null;

            Debug.Log($"Dispose: {GetType().Name}");
        }

        private string GetStartHistoryMsg()
        {
            return $"Разыграна карта: ";
        }

        private string GetEndHistoryMsg()
        {
            return $"Карта ушла в бито: ";
        }

        protected void Play()
        {
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, GetName(), "START", "EFFECT");
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, _card.EffectConfig.Type.ToString(), "START", "ORIGINAL_EFFECTTYPE");
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, _playedEffectType.ToString(), "START", "PLAYED_EFFECTTYPE");
            HistoryData historyData = new HistoryData(_activePerson, GetStartHistoryMsg(), new HistoryCardData(_card));
            _historyRoot.AddMsg(historyData);

            Playing().Forget();
        }

        protected abstract UniTask OnPlaying();
        protected abstract string GetName();

        private async UniTask Playing()
        {
            await UniTask.WaitForSeconds(0.1f, cancellationToken: Token);
            _effectDuration.SetDuration(_duration);

            await OnPlaying();

            if (Mathf.Approximately(_endEffectDelay, 0f) == false)
                await UniTask.WaitForSeconds(_endEffectDelay, cancellationToken: Token);

            IsComplete = true;
        }
    }
}