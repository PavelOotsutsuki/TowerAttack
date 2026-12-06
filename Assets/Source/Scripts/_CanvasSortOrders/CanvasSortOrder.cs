using System.Collections.Generic;
using Tools;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace CanvasSortOrders
{
    [RequireComponent(typeof(Canvas))]
    public abstract class CanvasSortOrder : TowerAttackMonoBehaviour, IAutomaticFillComponents
    {
        [SerializeField] private Canvas _canvas;

        private int _defaultIndex;

        public void Init()
        {
            StartInit();

            _defaultIndex = _canvas.sortingOrder;
        }

        protected override void OnBeforeDestroy()
        {
            _canvas = null;

            base.OnBeforeDestroy();
        }

        public void SetDefaultIndex()
        {
            CheckThis();

            _canvas.sortingOrder = _defaultIndex;
        }

        public void SetSortIndex(int sortIndex)
        {
            CheckThis();

            _canvas.sortingOrder = sortIndex;
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineCanvas()
            };

            return list;
        }

        [ContextMenu(nameof(DefineCanvas))]
        private ComponentAttachInfo DefineCanvas()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _canvas, ComponentLocationTypes.InThis);
        }
        #endregion 
    }
}