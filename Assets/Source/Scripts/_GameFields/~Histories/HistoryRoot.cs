using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Cards.Views;
using Tools;

namespace GameFields.Histories
{
    public class HistoryRoot : TowerAttackDisposableClass, IHistoryCardLinkHandler
    {
        private List<HistoryData> _historyMsg; // readonly
        private readonly int _maxCountHistoryPositions = 500;

        private IHistoryInputType _historyInputType; // readonly
        // private readonly FightProcessDBManager _fightProcessDBManager; // Сейчас не надо ,но пока оставлю. Мб захожу логировать историю

        public event Action<string> OnChangedByText;
        public event Action OnChangedWithoutText;

        public HistoryRoot(IHistoryInputType historyInputType)
        {
            _historyInputType = historyInputType;

            _historyMsg = new List<HistoryData>();
            // _fightProcessDBManager = fightProcessDBManager;
        }

        protected override void OnDispose()
        {
            if (_historyMsg != null)
            {
                if (_historyMsg.Count > 0)
                {
                    foreach (HistoryData historyData in _historyMsg)
                    {
                        historyData.Dispose();
                    }
                }
            }

            _historyMsg = null;
            _historyInputType = null;
            OnChangedByText = null;
            OnChangedWithoutText = null;

            base.OnDispose();
        }

        CardViewData IHistoryCardLinkHandler.GetDataByLink(string link)
        {
            CheckThis();

            string[] linkData = link.Split('|');

            if (linkData.Length != 2)
                throw new Exception("Ошибка ссылки на данные карты");

            int historyDataIndex = Convert.ToInt32(linkData[0]);
            int historyCardDataIndex = Convert.ToInt32(linkData[1]);

            return _historyMsg[historyDataIndex].GetCardViewData(historyCardDataIndex);
        }

        public string GetHistoryList(bool cardAsNumber)
        {
            CheckThis();

            if (_historyMsg.Count == 0)
                return "Пока ничего нет!";

            StringBuilder historyList = new StringBuilder();

            for (int i = _historyMsg.Count - 1; i >= 0; i--)
            {
                if (i != _historyMsg.Count - 1)
                    historyList.Append("\n--------------\n");

                historyList.Append(_historyMsg[i].GetFullMsg(cardAsNumber, i));
            }

            return historyList.ToString();
        }

        public void AddMsg(HistoryData historyData)
        {
            CheckThis();

            if (_historyMsg.Count > _maxCountHistoryPositions)
            {
                historyData.Dispose();
                throw new Exception("Слишком много msg в истории");
            }

            // Проверяем есть ли идентичные записи
            if (IsDuplicate(historyData))
            {
                historyData.Dispose();
                return;
            }

            //_fightProcessDBManager.WriteFightProcessAction(historyData.TurnForDB, historyData.IsPlayersAction, historyData.FirstData.Number, historyData.Msg, null);
            // Проверяем должна ли входить в существующую
            if (IsExtra(historyData) == false)
            {
                if (_historyMsg.Count == _maxCountHistoryPositions)
                {
                    HistoryData deletedData = _historyMsg[0];
                    _historyMsg.Remove(deletedData);
                    deletedData.Dispose();
                }

                _historyMsg.Add(historyData);
            }

            OnChangedByText?.Invoke(GetHistoryList(_historyInputType.IsCardAsNumber));
            OnChangedWithoutText?.Invoke();
        }

        private bool IsDuplicate(HistoryData historyData)
        {
            HistoryData findedData = _historyMsg.Where(d => d.GetFullMsg(false, -1) == historyData.GetFullMsg(false, -1)).FirstOrDefault();

            if (findedData != null)
            {
                //Debug.Log("Нашлась копия истории!");

                if (findedData.EqualsCardViewData(historyData))
                {
                    //Debug.Log("Нашлась ПОЛНАЯ копия истории!");
                    return true;
                }
            }

            return false;
        }

        private bool IsExtra(HistoryData historyData)
        {
            HistoryData findedData = _historyMsg.Where(d => d.GetActionMsg() == historyData.GetActionMsg()).FirstOrDefault();

            if (findedData != null)
            {
                //Debug.Log("Нашлась EXTRA истории!");

                findedData.AddCard(historyData.FirstData);
                return true;
            }

            return false;
        }
    }
}