using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Cards;
using GameFields.CardTransits;
using GameFields.Histories;
using Servers;
using Tools;
using UnityEngine;

namespace GameFields.Persons.Fires
{
    public abstract class FirePool : TowerAttackDisposableClass, IFirePoolSeatable, IPersonObject
    {
        private const float CenterRotation = 90f;

        private readonly float _maxCoordinateX;
        private readonly float _maxCoordinateY;
        private readonly float _minCoordinateX;
        private readonly float _minCoordinateY;
        private readonly float _cardRotationOffset = 30f;

        private List<Card> _fireList; // readonly
        private Transform _parent; // readonly
        private ExtraFireSeatActionRoot _extraFireSeatActionRoot; // readonly
        private HistoryRoot _historyRoot; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly

        public FirePool(Transform parent, ExtraFireSeatActionRoot extraFireSeatActionRoot, HistoryRoot historyRoot, FightProcessDBManager fightProcessDBManager)
        {
            _fireList = new List<Card>();
            _parent = parent;
            _extraFireSeatActionRoot = extraFireSeatActionRoot;
            _historyRoot = historyRoot;
            _fightProcessDBManager = fightProcessDBManager;

            _maxCoordinateX = ((RectTransform)parent).rect.width / 2f;
            _maxCoordinateY = ((RectTransform)parent).rect.height / 2f;
            _minCoordinateX = _maxCoordinateX * -1;
            _minCoordinateY = _maxCoordinateY * -1;
        }

        protected override void OnDispose()
        {
            _extraFireSeatActionRoot.Dispose();

            _fireList = null;
            _parent = null;
            _extraFireSeatActionRoot = null;
            _historyRoot = null;
            _fightProcessDBManager = null;

            base.OnDispose();
        }

        public IReadOnlyList<Card> FireList { get { CheckThis(); return _fireList; } }
        public int Count { get { CheckThis(); return _fireList.Count; } }

        private bool? IsPlayersAction => this is IPlayerObject ? true : this is IEnemyAIObject ? false : null;

        public void SeatCard(Card card, ICardSeatable cardSeatable, int index, CallbackHandler callbackHandler)
        {
            CheckThis();

            card.gameObject.SetActive(false);
            card.ResetDrag();

            _extraFireSeatActionRoot.Play(card, cardSeatable, index, callbackHandler);

            Seat(card);


            //string cardName = card.CurrentSide == SideType.Front ? card.Name.ToUpper() : "?";

            HistoryData historyData = new HistoryData(this, "Сожжена карта: ", new HistoryCardData(card));
            _historyRoot.AddMsg(historyData);
        }

        public int IndexOf(Card card)
        {
            CheckThis();

            return _fireList.IndexOf(card);
        }

        public void Remove(Card card)
        {
            CheckThis();

            card.Rise();

            _fireList.Remove(card);

            //string cardName = card.CurrentSide == SideType.Front ? card.Name.ToUpper() : "?";
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, card.LogID, "RISE", GetName());
            WriteFullListIntoDB();
            HistoryData historyData = new HistoryData(this, "Восстановлена карта: ", new HistoryCardData(card));
            _historyRoot.AddMsg(historyData);
        }

        public void Clear()
        {
            CheckThis();

            _fireList.Clear();
            WriteFullListIntoDB();
        }

        private void Seat(Card card)
        {
            card.SetActiveInteraction(false);
            card.RORTransform.SetParent(_parent);
            card.CardMovement.MoveLocalInstantly(FindCardSeatPosition(), FindCardSeatRotation());
            _fireList.Add(card);
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, card.LogID, "FIRE", GetName());
            WriteFullListIntoDB();
        }

        private Vector3 FindCardSeatPosition()
        {
            float xCoordinate = Random.Range(_minCoordinateX, _maxCoordinateX);
            float yCoordinate = Random.Range(_minCoordinateY, _maxCoordinateY);

            return new Vector3(xCoordinate, yCoordinate, 0f);
        }

        private Vector3 FindCardSeatRotation()
        {
            float zRotation = Random.Range(CenterRotation - _cardRotationOffset, CenterRotation + _cardRotationOffset);

            return new Vector3(0f, 0f, zRotation);
        }

        private void WriteFullListIntoDB()
        {
            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, IsPlayersAction, GetSerializedCards(), "FULLLIST", GetName());
        }

        private string GetSerializedCards()
        {
            return JsonSerializer.Serialize(_fireList.Select(c => c.LogID));
        }

        protected abstract string GetName();
    }
}