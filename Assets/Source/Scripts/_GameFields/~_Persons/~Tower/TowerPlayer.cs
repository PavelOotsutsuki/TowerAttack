using System.Collections.Generic;
using System.Threading;
using Cards;
using GameFields.Persons.ConfirmableNumbersView;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace GameFields.Persons.Towers
{
    public class TowerPlayer : Tower, IPlayerObject
    {
        [SerializeField] private TowerPlayerHelper _towerPlayerHelper;

        public override void Init(ConfirmableNumbers confirmableNumbers, ICardCreator cardCreator, CancellationToken fightToken)
        {
            base.Init(confirmableNumbers, cardCreator, fightToken);

            _towerPlayerHelper.Init(GetCardViewData, fightToken);
        }

        protected override void OnBeforeDestroy()
        {
            _towerPlayerHelper = null;
            
            base.OnBeforeDestroy();
        }

        public override void SeatCard(Card card)
        {
            CheckThis();

            if (HasFreeSeat)
            {
                _towerPlayerHelper.Activate();
            }
            else
            {
                _towerPlayerHelper.Deactivate();
            }

            base.SeatCard(card);
        }

        protected override string GetName() => nameof(TowerPlayer);

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(TowerPlayer))]
        public override List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineTowerPlayerHelper()
            };

            list.AddRange(base.DefineAllComponents());

            return list;
        }

        [ContextMenu(nameof(DefineTowerPlayerHelper))]
        private ComponentAttachInfo DefineTowerPlayerHelper()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _towerPlayerHelper, ComponentLocationTypes.InScene);
        }
        #endregion
    }
}