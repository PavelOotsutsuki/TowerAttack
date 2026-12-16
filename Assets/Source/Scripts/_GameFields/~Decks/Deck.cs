using System.Collections.Generic;
using UnityEngine;
using Tools;
using Cards;
using Tools.Utils.FillComponents;
using System;
using System.Linq;
using Tools.Utils;
using GameFields.Seats;
using Cards.Views;
using GameFields.CardTransits;
using System.Threading;
using Servers;
using Zenject;
using System.Text.Json;

namespace GameFields.Decks
{
    public class Deck : TowerAttackMonoBehaviour, IAutomaticFillComponents, IDeckTake, IDeckView, ITransitable, ICardsCounter//, IDeckSeatable
    {
        [SerializeField] private DeckCardContainer _cardContainer;
        [SerializeField] private DeckCardBackViewer _cardBackViewer;
        [SerializeField] private DeckHelper _deckHelper;
        [SerializeField] private int _countCardsInGroup = 10;
        [Inject] private FightProcessDBManager _fightProcessDBManager;

        private readonly float _startCardAddPositionX = 0f;
        private readonly float _startCardAddPositionY = 0f;
        private List<Seat> _seats; // Да, не ридонли. Из-за Shuffle. Не хорошо, но и не хуево // UPD: норм
        //[Inject] private FightProcessDBManager _fightProcessDBManager;

        private SeatPool _deckSeatPool;

        public event Action OnSeatsCountChange;

        public int CountCards { get { CheckThis(); return _seats.Count; } }

        public IEnumerable<Card> AllCards { get { CheckThis(); return _seats.Select(s => s.Card); } }

        public void Init(SeatPool seatPool, IEnumerable<Card> cards, CancellationToken fightToken, bool withShuffle)
        {
            StartInit();

            _seats = new List<Seat>();

            _deckSeatPool = seatPool;
            _cardBackViewer.Init(_startCardAddPositionX, _startCardAddPositionY);
            _deckHelper.Init(fightToken);

            foreach (Card card in cards)
            {
                SeatCard(card, _seats.Count);
                //Seat deckSeat = GetSeat();
                //deckSeat.SetCard(card, SideType.Back, 0f);

                //_seats.Add(deckSeat);

                //BindCard(card.ReadOnlyRectTransform, card.CardMovement);
            }

            if (withShuffle)
                ShuffleCards();
        }

        protected override void OnBeforeDestroy()
        {
            _cardContainer = null;
            _cardBackViewer = null;
            _deckHelper = null;
            _fightProcessDBManager = null;
            _seats = null;
            _deckSeatPool = null;
            OnSeatsCountChange = null;

            base.OnBeforeDestroy();
        }

        public bool IsHasCards(int count, IEnumerable<int> exceptions = null)
        {
            CheckThis();

            exceptions ??= new List<int>();

            return _seats.Where(c => exceptions.Contains(c.Card.ViewData.Number) == false).Count() >= count;
        }

        public bool Contains(int number)
        {
            CheckThis();

            return _seats.Select(c => c.Card.ViewData.Number).Contains(number);
        }

        public void SeatCard(Card card, int index = -1)
        {
            CheckThis();

            bool isShuffle = index == -1;

            if (index < 0 || index > _seats.Count)
                index = _seats.Count;

            Seat deckSeat = GetSeat();
            deckSeat.SetCard(card, SideType.Back, 0.5f);

            CheckBackViewer();

            _seats.Insert(index, deckSeat);

            OnSeatsCountChange?.Invoke();
            WriteFullListIntoDB();

            if (isShuffle)
                ShuffleCards();
        }

        public Card TakeTopCard()
        {
            CheckThis();

            return TakeCardByIndex(_seats.Count - 1);
        }

        public int IndexOf(Card card)
        {
            CheckThis();

            Seat seat = _seats.Where(s => s.Card == card).FirstOrDefault();

            if (seat == null)
                throw new Exception("Заебал. Как ты вообще сюда попал. Херли ты берешь карту из деки если её тут нет");

            return _seats.IndexOf(seat);
        }

        public bool TryTakeAwayCard(Card card)
        {
            CheckThis();

            if (IsHasCards(1) == false)
                return false;

            RemoveCard(card);

            return true;
        }

        public IReadOnlyList<Card> ViewRandomCards(int count, IEnumerable<int> exceptions)
        {
            CheckThis();

            List<int> existingIndices = new List<int>();
            List<Card> result = new List<Card>();

            IReadOnlyList<Seat> seats = Utils.Shuffle(_seats);

            for (int c = 0; c < count; c++)
            {
                for (int i = 0; i < seats.Count; i++)
                {
                    if (existingIndices.Contains(seats[i].Card.ViewData.Number) == false && exceptions.Contains(seats[i].Card.ViewData.Number) == false)
                    {
                        result.Add(seats[i].Card);
                        existingIndices.Add(seats[i].Card.ViewData.Number);
                    }
                }
            }

            if (result.Count < count)
            {
                for (int c = result.Count - 1; c < count; c++)
                {
                    for (int i = 0; i < seats.Count; i++)
                    {
                        if (exceptions.Contains(seats[i].Card.ViewData.Number) == false)
                        {
                            result.Add(seats[i].Card);
                            existingIndices.Add(seats[i].Card.ViewData.Number);
                        }
                    }
                }
            }

            if (result.Count < count)
            {
                for (int c = result.Count - 1; c < count; c++)
                {
                    for (int i = 0; i < seats.Count; i++)
                    {
                        result.Add(seats[i].Card);
                        existingIndices.Add(seats[i].Card.ViewData.Number);
                    }
                }
            }

            if (result.Count < count)
                throw new Exception("Ошибка вычисления чисел. Слишком мало карт!");

            return result;
        }

        public Card ViewCardFromTopDeck(int index = 0)
        {
            CheckThis();

            return _seats[_seats.Count - 1 - index].Card;
        }

        public Card ViewCardFromEndDeck(int index = 0)
        {
            CheckThis();

            return _seats[index].Card;
        }

        private Card TakeCardByIndex(int index)
        {
            //Seat seat = _seats[index];
            Card card = _seats[index].Card;

            RemoveCard(card);

            return card;
        }

        private void ShuffleCards()
        {
            _seats = Utils.Shuffle(_seats);
            WriteFullListIntoDB();
        }

        private void RemoveCard(Card card)
        {
            Seat seat = _seats.Where(s => s.Card == card).FirstOrDefault();

            if (seat == null)
                throw new Exception("Пытаетесь удалить карту которой нет в Seat-а");

            _seats.Remove(seat);
            _deckSeatPool.ReturnInPool(seat);
            // seat.Reset();

            OnSeatsCountChange?.Invoke();
            WriteFullListIntoDB();

            CheckBackViewer();
        }

        private void CheckBackViewer()
        {
            int countNeed = (AllCards.Count() + (_countCardsInGroup - 1)) / _countCardsInGroup;

            while (countNeed > _cardBackViewer.Count)
            {
                _cardBackViewer.Add();
            }

            while (countNeed < _cardBackViewer.Count)
            {
                _cardBackViewer.Remove();
            }
        }

        private Seat GetSeat()
        {
            Seat deckSeat = _deckSeatPool.GetSeat(nameof(Deck), null);
            deckSeat.ReadOnlyTransform.SetParent(_cardContainer.GetTransform());
            deckSeat.SetLocalPositionValues(new Vector2(_startCardAddPositionX, _startCardAddPositionY), Quaternion.identity.eulerAngles);
            return deckSeat;
        }

        private void WriteFullListIntoDB()
        {
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, null, GetSerializedCards(), "FULLLIST", GetType().Name);
        }

        private string GetSerializedCards()
        {
            return JsonSerializer.Serialize(AllCards.Select(c => c.LogID));
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(Deck))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineDeckCardContainer(),
                DeckCardBackViewer(),
                DeckCardDeckHelper()
            };

            return list;
        }

        [ContextMenu(nameof(DefineDeckCardContainer))]
        private ComponentAttachInfo DefineDeckCardContainer()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _cardContainer, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DeckCardBackViewer))]
        private ComponentAttachInfo DeckCardBackViewer()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _cardBackViewer, ComponentLocationTypes.InChildren);
        }

        [ContextMenu(nameof(DeckCardDeckHelper))]
        private ComponentAttachInfo DeckCardDeckHelper()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _deckHelper, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}