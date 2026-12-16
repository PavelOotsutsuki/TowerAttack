using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using GameFields.InformationLabels;
using Servers;
using Tools;
using Tools.UI;

namespace GameFields.Persons.SelectMenues.Choices
{
    public class ChoiceResultHandlerPlayer : TowerAttackDisposableClass, ISelectResultHandler, ICompletable, IPlayerObject
    {
        private const string SuccessDefaultMessage = "\n\nВЕРНО: ";
        private const string FalledDefaultMessage = "\n\nНЕВЕРНО: ";

        private InformationLabel _informationLabel; // readonly
        private InformationLabelData _informationLabelData; // readonly
        private FightProcessDBManager _fightProcessDBManager; // readonly
        //private readonly string _defaultMessage;

        //private readonly List<string> _successMessages;
        //private readonly List<string> _errorMessages;

        private Dictionary<ResultType, ResultMessageData> _resultMessageData; // readonly

        private bool _isComplete;

        //public ChoiceResultHandler(InformationLabel informationLabel, string defaultMessage)
        //{
        //    _isComplete = false;

        //    _informationLabel = informationLabel;
        //    _defaultMessage = defaultMessage;
        //}

        public ChoiceResultHandlerPlayer(InformationLabel informationLabel, InformationLabelData informationLabelData,
            FightProcessDBManager fightProcessDBManager)
        {
            _isComplete = false;

            _informationLabel = informationLabel;
            _informationLabelData = informationLabelData;
            _fightProcessDBManager = fightProcessDBManager;

            List<string> successMessages = new List<string>()
            {
                "Воу, молодец! Угадал! Что-то из этого верно",
                "Сверхразум! Но что именно из этого?",
                "Не спеши ты так, мы же только разогрелись, а ты уже угадываешь",
                "Ой-ой, мне уже страшно. Одно из них верно",
                "А ты достойный соперник! Верно!",
                "Ладно, поддамся тебе. Это было верно",
            };

            List<string> falledMessages = new List<string>()
            {
                "Ха, промазал!",
                "Бедняжка, в следующий раз повезет",
                "Бедняжка, в следующий раз повезет(нет, хи-хи)",
                "Твоему мастерству неугадывая нет равных",
                "Мимо, друг",
                "Неа, не угадал",
                "Нее, совсем не то",
            };

            _resultMessageData = new Dictionary<ResultType, ResultMessageData>
            {
                { ResultType.Success, new ResultMessageData(successMessages, SuccessDefaultMessage) },
                { ResultType.Falled, new ResultMessageData(falledMessages, FalledDefaultMessage) }
            };
        }

        protected override void OnDispose()
        {
            if (_resultMessageData != null)
            {
                if (_resultMessageData.Count > 0)
                {
                    foreach (KeyValuePair<ResultType, ResultMessageData> messageData in _resultMessageData)
                    {
                        messageData.Value.Dispose();
                    }
                }
            }

            _informationLabel = null;
            _informationLabelData = null;
            _fightProcessDBManager = null;
            _resultMessageData = null;

            base.OnDispose();
        }

        public bool IsComplete { get { CheckThis(); return _isComplete; } }

        public void SetResult(SetSelectResultData data)
        {
            CheckThis();
            //if (data is not SetChoiceResultData)
            //    throw new NotImplementedException();

            //SetChoiceResultData extraData = data as SetChoiceResultData;
            _isComplete = false;

            string selectResult = data.ResultType == ResultType.Success ? "SUCCESS" : data.ResultType == ResultType.Falled ? "FALLED" : throw new System.Exception("Unknown ResultType");

            _fightProcessDBManager.WriteFightProcessAction(Fight.TurnNumber, true, null, selectResult, nameof(ChoiceResultHandlerPlayer));

            string defaultMessage = _informationLabelData.DefaultInformationLabelText + _resultMessageData[data.ResultType].GetText();

            LabelActivateData labelActivateData = new LabelActivateData(defaultMessage + data.Message);
            InformationLabelActivateData informationLabelActivateData = new InformationLabelActivateData(labelActivateData);
            _informationLabel.Activate(informationLabelActivateData);

            WaitingView(data.Token).Forget();
        }

        private async UniTask WaitingView(CancellationToken token)
        {
            await UniTask.WaitUntil(() => _informationLabel.IsComplete, cancellationToken: token);

            _isComplete = true;
        }
    }
}