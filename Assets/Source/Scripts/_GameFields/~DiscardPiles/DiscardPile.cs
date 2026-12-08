using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using Cards;
using Cards.Views;
using Cysharp.Threading.Tasks;
using GameFields.CardTransits;
using GameFields.Seats;
using GameFields.Signals;
using Servers;
using Tools;
using Tools.Utils;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace GameFields.DiscardPiles
{
    public class DiscardPile : TowerAttackDisposableClass, ICardView, ITransitable
    {
        private const float CenterRotation = 90f;

        private List<Seat> _seats = new List<Seat>(); // readonly
        private DiscardPileConfig _discardPileConfig; // readonly
        private readonly float _maxCoordinateX;
        private readonly float _maxCoordinateY;
        private readonly float _minCoordinateX;
        private readonly float _minCoordinateY;
        private SeatPool _discardPileSeatPool; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly

        private SignalBus _bus; // readonly

        public DiscardPile(SeatPool seatPool, SignalBus bus, DiscardPileConfig discardPileConfig,
            FightProcessDBManager fightProcessDBManager)
        {
            _discardPileConfig = discardPileConfig;
            _maxCoordinateX = _discardPileConfig.RectTransform.rect.width / 2f;
            _maxCoordinateY = _discardPileConfig.RectTransform.rect.height / 2f;
            _minCoordinateX = _maxCoordinateX * -1;
            _minCoordinateY = _maxCoordinateY * -1;
            _discardPileSeatPool = seatPool;
            _bus = bus;
            _fightProcessDBManager = fightProcessDBManager;
            _bus.Subscribe<DiscardCardsSignal>(OnDiscardCardsSignal);
        }
        public IEnumerable<Card> AllCards { get { CheckThis(); return _seats.Select(s => s.Card).ToList(); } } // ToList - чтобы далее работать с копией

        protected override void OnDispose()
        {
            _bus.Unsubscribe<DiscardCardsSignal>(OnDiscardCardsSignal);

            _seats = null;
            _discardPileConfig = null;
            _discardPileSeatPool = null;
            _fightProcessDBManager = null;
            _bus = null;

            base.OnDispose();
        }

        private void OnDiscardCardsSignal(DiscardCardsSignal signal)
        {
            CheckThis();

            Card card = signal.Card;
            CancellationToken token = signal.Token;

            int index = _seats.Count;

            card.SetActiveInteraction(false);

            CallbackHandler cardAnimationCallbackHandler = new CallbackHandler();

            Seat discardPileSeat = GetSeat();
            discardPileSeat.SetCard(card, SideType.Back, _discardPileConfig.StartCardTranslateSpeed, cardAnimationCallbackHandler, token);
            //TODO: add seat removing
            _seats.Insert(index, discardPileSeat);
            WriteFullListIntoDB();

            DiscardCardAnimation discardCardAnimation = new DiscardCardAnimation(_discardPileConfig.DiscardCardAnimationData, _discardPileConfig.RectTransform, card, cardAnimationCallbackHandler);
            discardCardAnimation.Play(token);

            WaitUntilDispose(discardCardAnimation, cardAnimationCallbackHandler, token).Forget();
        }

        private async UniTask WaitUntilDispose(IDisposable animation, CallbackHandler callbackHandler,  CancellationToken token)
        {
            await UniTask.WaitUntil(() => callbackHandler.IsComplete, cancellationToken: token);

            animation.Dispose();
        }

        public void SeatCard(Card card, int index = -1)
        {
            CheckThis();

            if (index < 0 || index > _seats.Count)
                index = _seats.Count;

            card.SetActiveInteraction(false);

            Seat discardPileSeat = GetSeat();
            discardPileSeat.SetCard(card, SideType.Back, _discardPileConfig.StartCardTranslateSpeed);
            //TODO: add seat removing
            _seats.Insert(index, discardPileSeat);
            WriteFullListIntoDB();
        }

        public bool TryTakeAwayCard(Card card)
        {
            CheckThis();

            Seat seat = _seats.Where(s => s.Card == card).FirstOrDefault();

            if (seat == null)
                return false;

            _seats.Remove(seat);
            seat.Reset();
            WriteFullListIntoDB();

            return true;
        }

        public IReadOnlyList<Card> ViewRandomCards(int count, IEnumerable<int> exceptions)
        {
            CheckThis();

            List<int> existingIndices = new List<int>();
            List<Card> result = new List<Card>();

            IReadOnlyList<Card> cards = Utils.Shuffle(_seats.Select(s => s.Card));

            for (int c = 0; c < count; c++)
            {
                for (int i = 0; i < cards.Count; i++)
                {
                    if (existingIndices.Contains(cards[i].ViewData.Number) == false && exceptions.Contains(cards[i].ViewData.Number) == false)
                    {
                        result.Add(cards[i]);
                        existingIndices.Add(cards[i].ViewData.Number);
                    }
                }
            }

            if (result.Count < count)
            {
                for (int c = result.Count - 1; c < count; c++)
                {
                    for (int i = 0; i < cards.Count; i++)
                    {
                        if (exceptions.Contains(cards[i].ViewData.Number) == false)
                        {
                            result.Add(cards[i]);
                            existingIndices.Add(cards[i].ViewData.Number);
                        }
                    }
                }
            }

            if (result.Count < count)
            {
                for (int c = result.Count - 1; c < count; c++)
                {
                    for (int i = 0; i < cards.Count; i++)
                    {
                        result.Add(cards[i]);
                        existingIndices.Add(cards[i].ViewData.Number);
                    }
                }
            }

            if (result.Count < count)
                throw new Exception("Ошибка вычисления чисел. Слишком мало карт!");

            return result;
        }

        public bool IsHasCards(int count, IEnumerable<int> exceptions = null)
        {
            CheckThis();

            exceptions ??= new List<int>();

            return _seats.Where(s => exceptions.Contains(s.Card.ViewData.Number) == false).Count() >= count;
            // return _seats.Count(s => exceptions.Contains(s.Card.ViewData.Number) == false) >= count; // Компилятор пишет что это лучше, надо протестить
        }

        public bool Contains(int number)
        {
            CheckThis();

            return _seats.Select(s => s.Card.ViewData.Number).Contains(number);
        }

        public int IndexOf(Card card)
        {
            CheckThis();

            return _seats.IndexOf(_seats.Where(s => s.Card == card).First());
        }

        private Seat GetSeat()
        {
            Seat discardPileSeat = _discardPileSeatPool.GetSeat(nameof(DiscardPile), null);
            discardPileSeat.ReadOnlyTransform.SetParent(_discardPileConfig.RectTransform);
            discardPileSeat.SetLocalPositionValues(FindCardSeatPosition(), FindCardSeatRotation());
            return discardPileSeat;
        }

        private Vector3 FindCardSeatPosition()
        {
            float xCoordinate = Random.Range(_minCoordinateX, _maxCoordinateX);
            float yCoordinate = Random.Range(_minCoordinateY, _maxCoordinateY);

            return new Vector3(xCoordinate, yCoordinate, 0f);
        }

        private Vector3 FindCardSeatRotation()
        {
            float zRotation = Random.Range(CenterRotation - _discardPileConfig.CardRotationOffset, CenterRotation + _discardPileConfig.CardRotationOffset);

            return new Vector3(0f, 0f, zRotation);
        }

        private void WriteFullListIntoDB()
        {
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, null, GetSerializedCards(), "FULLLIST", GetType().Name);
        }

        private string GetSerializedCards()
        {
            return JsonSerializer.Serialize(AllCards.Select(c => c.LogID));
        }
    }
}