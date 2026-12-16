using Cysharp.Threading.Tasks;
using GameFields.DiscardPiles;
using GameFields.InformationLabels;
using Servers;
using Tools.UI;

namespace GameFields.Persons.SelectMenues.Attacks
{
    public class AttackResultHandlerEnemyAI : AttackResultHandler//, IPlayerObject
    {
        private InformationLabel _informationLabel; // readonly
        private InformationLabelData _informationLabelData; // readonly

        public AttackResultHandlerEnemyAI(DiscardPile discardPile, LoseActions loseActions,
            IAttackCardKeeper attackCardKeeper, AttackResultHandlerData data, InformationLabel informationLabel,
            InformationLabelData informationLabelData, FightProcessDBManager fightProcessDBManager) :
            base(discardPile, loseActions, attackCardKeeper, data, fightProcessDBManager)
        {
            _informationLabel = informationLabel;
            _informationLabelData = informationLabelData;
        }

        protected override void OnDispose()
        {
            _informationLabel = null;
            _informationLabelData = null;
            
            base.OnDispose();
        }

        protected override bool? IsPlayersAction => false;
        protected override string GetName() => nameof(AttackResultHandlerEnemyAI);

        protected override async UniTask OnSettingResult(SetSelectResultData data)
        {
            await base.OnSettingResult(data);

            LabelActivateData labelActivateData = new LabelActivateData(_informationLabelData.DefaultInformationLabelText + data.Message);
            InformationLabelActivateData informationLabelActivateData = new InformationLabelActivateData(labelActivateData);
            _informationLabel.Activate(informationLabelActivateData);

            await UniTask.WaitUntil(() => _informationLabel.IsComplete, cancellationToken: data.Token);
        }
    }
}