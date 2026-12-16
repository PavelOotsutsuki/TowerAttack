using System.Collections.Generic;
using GameFields.Persons.ConfirmableNumbersView;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GameFields.Persons.Towers
{
    [RequireComponent(typeof(CanvasGroup))]
    public class TowerEnemyHelper : TowerAttackMonoBehaviour, IWorkable, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private CanvasGroup _canvasGroup;

        private ConfirmableNumbersViewRoot _confirmableNumbersViewRoot;

        public bool? IsActive { get; private set; } = null;

        public void Init(ConfirmableNumbersViewRoot confirmableNumbersViewRoot)
        {
            StartInit();

            _confirmableNumbersViewRoot = confirmableNumbersViewRoot;
            _canvasGroup.blocksRaycasts = false;
        }

        protected override void OnBeforeDestroy()
        {
            _canvasGroup = null;
            _confirmableNumbersViewRoot = null;

            base.OnBeforeDestroy();
        }

        public void Activate()
        {
            CheckThis();

            if (IsActive == true)
                return;

            IsActive = true;
            //Debug.Log("TowerEnemyHelper.Activate");

            _canvasGroup.blocksRaycasts = true;
        }

        public void Deactivate()
        {
            CheckThis();

            if (IsActive == false)
                return;

            IsActive = false;
            //Debug.Log("TowerEnemyHelper.Deactivate");

            _canvasGroup.blocksRaycasts = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            CheckThis();
            //Debug.Log("TowerEnemyHelper.OnPointerEnter");
            _confirmableNumbersViewRoot.Activate();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            CheckThis();
            //Debug.Log("TowerEnemyHelper.OnPointerExit");
            _confirmableNumbersViewRoot.Deactivate();
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(TowerPlayerHelper))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineCanvasGroup()
            };

            return list;
        }

        [ContextMenu(nameof(DefineCanvasGroup))]
        private ComponentAttachInfo DefineCanvasGroup()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _canvasGroup, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}