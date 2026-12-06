using System.Collections.Generic;
using Tools.Utils.FillComponents;
using UnityEngine;

namespace Tools
{
    public abstract class Container : TowerAttackMonoBehaviour, IAutomaticFillComponents
    {
        [SerializeField] private Transform _transform;
        protected override void OnBeforeDestroy()
        {
            base.OnBeforeDestroy();

            _transform = null;
        }

        public Transform GetTransform()
        {
            CheckThisIsAlive();

            return _transform;
        }

        #region AutomaticFillComponents
        [ContextMenu(nameof(DefineAllComponents) + nameof(Container))]
        public List<ComponentAttachInfo> DefineAllComponents()
        {
            List<ComponentAttachInfo> list = new List<ComponentAttachInfo>
            {
                DefineTransform()
            };

            return list;
        }

        [ContextMenu(nameof(DefineTransform))]
        private ComponentAttachInfo DefineTransform()
        {
            return AutomaticFillComponents.DefineComponent(this, ref _transform, ComponentLocationTypes.InThis);
        }
        #endregion
    }
}