using System.Collections.Generic;
using Cards;
using Cysharp.Threading.Tasks;
using GameFields.CommonAnimations;
using GameFields.Decks;
using GameFields.Persons.Discovers;
using GameFields.Seats;
using UnityEngine;
using Tools;
using GameFields.Persons.Hands;
using GameFields.Persons.Towers;
using Cards.Views;
using GameFields.CardTransits;
using System.Threading;
using System;
using Servers;
using GameFields.Persons;

namespace GameFields.StartFights
{
    public class StartTowerCardSelectionPlayer : StartTowerCardSelection, IPlayerObject
    {
        private readonly Deck _deck; // readonly
        private readonly ICardSeatable _hand; // readonly
        private readonly Discover _discover; // readonly
        private readonly FightProcessDBManager _fightProcessDBManager; // readonly

        private readonly StartTowerCardSelectionPlayerData _data; // readonly
        private readonly InvertCardAnimation _invertCardAnimation; // readonly

        private readonly Seat[] _seats; // readonly

        // private bool _isDisposed = false;

        public StartTowerCardSelectionPlayer(Deck deck, HandPlayer hand, TowerPlayer tower, Seat[] seats, Discover discover, StartTowerCardSelectionPlayerData data,
            FightProcessDBManager fightProcessDBManager) : base(tower)
        {
            _hand = hand;
            _data = data;
            _fightProcessDBManager = fightProcessDBManager;

            _seats = seats;
            _deck = deck;
            _discover = discover;

            _invertCardAnimation = new InvertCardAnimation(_data.InvertCardAnimationData);

            InitSeats();
        }

        // public override void Dispose()
        // {
        //     if (_isDisposed)
        //     {
        //         Debug.LogError($"Лишний Dispose() {GetType().Name}-а");
        //         return;
        //     }

        //     _isDisposed = true;
        //     Debug.Log($"Dispose: {GetType().Name}");

        //     base.Dispose();

        //     // _invertCardAnimation.Dispose();

        //     _deck = null;
        //     _hand = null;
        //     _discover = null;
        //     _fightProcessDBManager = null;
        //     _data = null;
        //     _invertCardAnimation = null;
        //     _seats = null;
        // }

        public override void StartProcess(CancellationToken token)
        {
            // if (_isDisposed)
            //     throw new Exception($"Объект {GetType().Name} is Disposed!");

            StartPlayerProcess(token).Forget();
        }

        private async UniTask StartPlayerProcess(CancellationToken token)
        {
            try
            {
                List<Card> cards = new List<Card>();

                await UniTask.WaitForSeconds(_data.WaitDurationForEnemyFirstCardsDraw, cancellationToken: token);

                for (int i = 0; i < _seats.Length; i++)
                {
                    Card card = _deck.TakeTopCard();
                    cards.Add(card);
                    _seats[i].SetCard(card, SideType.Front, _data.DrawCardsDuration, _data.DrawCardsScaleFactor);

                    await UniTask.WaitForSeconds(_data.WaitDurationBetweenDrawCards, cancellationToken: token);
                }

                if (_data.DrawCardsDuration - _data.WaitDurationBetweenDrawCards > 0)
                {
                    await UniTask.WaitForSeconds(_data.DrawCardsDuration - _data.WaitDurationBetweenDrawCards, cancellationToken: token);
                }

                foreach (Card card in cards)
                {
                    card.gameObject.SetActive(false);
                }

                DiscoverResult discoverResult = new DiscoverResult(callbackAfterSetResult: ActivateSeats);
                DiscoverActivateData discoverActivateData = new DiscoverActivateData(cards, _data.LabelMessage, discoverResult);
                _discover.Activate(discoverActivateData);

                await UniTask.WaitUntil(() => discoverResult.Result != null, cancellationToken: token);

                await UniTask.WaitForSeconds(_data.DelayAfterCardChoiceDone, cancellationToken: token);

                if (Tower.HasFreeSeat)
                {
                    foreach (Seat seat in _seats)
                    {
                        if (ReferenceEquals(seat.Card, discoverResult.Result) == false)
                        {
                            _hand.SeatCard(seat.Card);
                            //seat.Card.SetActiveInteraction(true);
                            //seat.Reset();
                        }
                        else
                        {
                            SeatCardInTower(seat, token).Forget();
                        }
                    }

                    // Ещё раз потому что при SeatCard идет перерасчет и interactable сбрасывается
                    foreach (Seat seat in _seats)
                    {
                        if (ReferenceEquals(seat.Card, discoverResult.Result) == false)
                        {
                            seat.Card.SetActiveInteraction(false);
                            seat.Reset();
                        }
                    }
                }
                else
                {
                    throw new Exception("Что-то не так, работяги");
                }
            }
            catch (Exception ex)
            {
                Debug.Log(ex.Message);
            }
        }

        private void ActivateSeats(IDiscoverable card)
        {
            foreach (Seat seat in _seats)
            {
                seat.Card.gameObject.SetActive(true);
            }
        }

        private async UniTask SeatCardInTower(Seat mySeat, CancellationToken token)
        {
            Card card = mySeat.Card;

            await UniTask.WaitForSeconds(_data.DelayBeforeStartProcessSeatCardInTower, cancellationToken: token);

            _invertCardAnimation.Play(card, token);

            await UniTask.WaitUntil(() => _invertCardAnimation.IsComplete, cancellationToken: token);

            mySeat.Reset();
            Tower.SeatCard(card);
        }

        private void InitSeats()
        {
            foreach (Seat seat in _seats)
            {
                seat.Init(_fightProcessDBManager);
                seat.SetOwner(nameof(StartTowerCardSelectionPlayer), true);
            }
        }
    }
}